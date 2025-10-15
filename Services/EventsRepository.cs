using System.Text;
using System.Text.Json;
using MunicipalServicesMvc.DataStructures;
using MunicipalServicesMvc.Models;

namespace MunicipalServicesMvc.Services
{
    /// <summary>
    /// NDJSON-backed store + rubric structures:
    ///  - SortedDictionary(by day), Dictionary(by category), HashSet(categories)
    ///  - PriorityQueue(upcoming), Queue(submission inbox)
    ///  - NEW: Dictionary by Id for O(1) lookups
    /// </summary>
    public sealed class EventsRepository
    {
        private readonly string _file;
        private readonly object _gate = new();

        // Indexes
        private readonly SortedDictionary<DateOnly, SinglyLinkedList<EventItem>> _byDate = new();
        private readonly Dictionary<string, SinglyLinkedList<EventItem>> _byCategory = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _categories = new(StringComparer.OrdinalIgnoreCase);
        private readonly PriorityQueue<EventItem, DateTime> _upcoming = new();
        private readonly Queue<EventItem> _submissionQueue = new();

        // NEW: fast Id index
        private readonly Dictionary<string, EventItem> _byId = new(StringComparer.OrdinalIgnoreCase);

        private readonly JsonSerializerOptions _json = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        public EventsRepository(string filePath)
        {
            _file = filePath;
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            if (File.Exists(_file)) LoadFromDisk();
            if (CountPublished() < 20) SeedIfEmpty(); // ensure there’s data incl. announcements
        }

        // ---------- Public API ----------

        public IEnumerable<string> Categories()
        { lock (_gate) return _categories.ToArray(); }

        public IEnumerable<EventItem> Upcoming(int take = 6)
        {
            lock (_gate)
            {
                // snapshot so we don’t mutate main PQ
                var pq = new PriorityQueue<EventItem, DateTime>(_upcoming.UnorderedItems);
                var n = 0;
                while (pq.Count > 0 && n < take)
                {
                    var e = pq.Dequeue();
                    if (e.IsPublished && !e.IsAnnouncement) { n++; yield return e; }
                }
            }
        }

        /// <summary>Core search over EVENTS only (announcements are shown separately).</summary>
        public IEnumerable<EventItem> Search(string? term, string? category, DateTime? from, DateTime? to, string? sort)
        {
            IEnumerable<EventItem> src = EnumeratePublished().Where(e => !e.IsAnnouncement);

            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
                src = src.Where(e => e.Category.ToString().Equals(category, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.Trim();
                src = src.Where(e =>
                    e.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    e.Summary.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    e.Tags.Any(t => t.Contains(term, StringComparison.OrdinalIgnoreCase)));
            }

            if (from.HasValue) src = src.Where(e => e.StartsAt >= from.Value);
            if (to.HasValue) src = src.Where(e => e.StartsAt <= to.Value);

            return Order(src, sort);
        }

        /// <summary>Newest announcements (not filterable in UI).</summary>
        public IEnumerable<EventItem> LatestAnnouncements(int take = 6) =>
            EnumeratePublished()
                .Where(e => e.IsAnnouncement)
                .OrderByDescending(e => e.StartsAt)
                .Take(take);

        // --------- O(1) Id lookup (uses _byId) ---------
        public EventItem? Find(string id)
        {
            lock (_gate)
            {
                if (_byId.TryGetValue(id, out var e)) return e;
                return null;
            }
        }

        public void IncrementPopularity(string id)
        {
            lock (_gate)
            {
                var e = Find(id);
                if (e is null) return;
                e.Popularity++;
                SaveAppendReplace();
            }
        }

        public void EnqueueSubmission(EventItem draft)
        {
            lock (_gate)
            {
                draft.IsPublished = false;
                _submissionQueue.Enqueue(draft);
                _byId[draft.Id] = draft; // keep id index in sync
                AppendToDisk(draft);
            }
        }

        /// <summary>Demo button: publish the next draft into the live store.</summary>
        public EventItem? PublishNextFromQueue()
        {
            lock (_gate)
            {
                if (_submissionQueue.Count == 0) return null;
                var e = _submissionQueue.Dequeue();
                e.IsPublished = true;
                Index(e);             // will also update _byId
                SaveAppendReplace();
                return e;
            }
        }

        // ---------- Internals ----------

        private IEnumerable<EventItem> EnumeratePublished()
        {
            foreach (var kv in _byDate)
                foreach (var e in kv.Value)
                    if (e.IsPublished) yield return e;
        }

        private IEnumerable<EventItem> EnumerateAll()
        {
            foreach (var kv in _byDate) foreach (var e in kv.Value) yield return e;
            foreach (var e in _submissionQueue) yield return e;
        }

        private int CountPublished()
        {
            var n = 0; foreach (var _ in EnumeratePublished()) n++; return n;
        }

        private IEnumerable<EventItem> Order(IEnumerable<EventItem> src, string? sort)
        {
            sort = (sort ?? "date").ToLowerInvariant();

            if (sort == "name")
            {
                var pq = new PriorityQueue<EventItem, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var e in src) pq.Enqueue(e, e.Title);
                while (pq.Count > 0) yield return pq.Dequeue();
                yield break;
            }
            if (sort == "category")
            {
                var pq = new PriorityQueue<EventItem, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var e in src) pq.Enqueue(e, e.Category.ToString());
                while (pq.Count > 0) yield return pq.Dequeue();
                yield break;
            }
            // default: date asc (soonest first)
            var q = new PriorityQueue<EventItem, DateTime>();
            foreach (var e in src) q.Enqueue(e, e.StartsAt);
            while (q.Count > 0) yield return q.Dequeue();
        }

        private void Index(EventItem e)
        {
            var day = DateOnly.FromDateTime(e.StartsAt);

            if (!_byDate.TryGetValue(day, out var byDay))
            {
                byDay = new SinglyLinkedList<EventItem>();
                _byDate[day] = byDay;
            }
            byDay.AddLast(e);

            var cat = e.Category.ToString();
            if (!_byCategory.TryGetValue(cat, out var byCat))
            {
                byCat = new SinglyLinkedList<EventItem>();
                _byCategory[cat] = byCat;
            }
            byCat.AddLast(e);

            _categories.Add(cat);

            // keep id index in sync
            _byId[e.Id] = e;

            // Only enqueue events into upcoming list
            if (e.IsPublished && !e.IsAnnouncement)
                _upcoming.Enqueue(e, e.StartsAt);
        }

        private void LoadFromDisk()
        {
            lock (_gate)
            {
                _byDate.Clear(); _byCategory.Clear(); _categories.Clear();
                _upcoming.Clear();
                _byId.Clear(); // keep Id map consistent with reload

                foreach (var line in File.ReadAllLines(_file, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var e = JsonSerializer.Deserialize<EventItem>(line, _json);
                    if (e is null) continue;

                    if (!e.IsPublished)
                    {
                        _submissionQueue.Enqueue(e);
                        _byId[e.Id] = e;
                        continue;
                    }

                    Index(e); // also fills _byId
                }
            }
        }

        private void AppendToDisk(EventItem e)
        {
            var json = JsonSerializer.Serialize(e, _json);
            File.AppendAllText(_file, json + Environment.NewLine, Encoding.UTF8);
        }

        private void SaveAppendReplace()
        {
            var sb = new StringBuilder();
            foreach (var e in EnumerateAll())
                sb.AppendLine(JsonSerializer.Serialize(e, _json));
            File.WriteAllText(_file, sb.ToString(), Encoding.UTF8);
        }

        public void SeedIfEmpty()
        {
            var now = DateTime.UtcNow.Date.AddHours(9);
            var rnd = new Random(42);

            // ---- 28 events
            var titles = new[]
            {
                "Planned Water Interruption – Ward {W}",
                "Road Resealing – {W} Avenue",
                "Youth Careers Expo",
                "Library Story Hour",
                "Community Policing Forum",
                "Recycling Drive – Bring Your Plastics",
                "Health Clinic Pop-Up",
                "Heritage Day Concert",
                "Small Business Permit Workshop",
                "Park Fun Run",
                "Storm Warning Briefing",
                "Road Safety Awareness",
                "Electricity Maintenance – Substation {W}",
                "Sanitation Upgrade – {W}",
                "Transport Committee Open Meeting",
                "Housing Information Session",
                "Community Clean-Up",
                "Farmers Market",
                "Beachfront Culture Festival",
                "Public Works Open Day"
            };

            for (int i = 0; i < 28; i++)
            {
                var dayOffset = rnd.Next(-10, 45);
                var start = now.AddDays(dayOffset).AddHours(rnd.Next(0, 6) * 2);
                var t = titles[rnd.Next(titles.Length)].Replace("{W}", $"Ward {rnd.Next(1, 10)}");

                var e = new EventItem
                {
                    Title = t,
                    Category = (EventCategory)rnd.Next(Enum.GetNames(typeof(EventCategory)).Length),
                    Summary = "Municipal event or announcement to serve local residents. Details available on site.",
                    StartsAt = start,
                    EndsAt = start.AddHours(2),
                    Venue = $"Community Hall {rnd.Next(1, 6)}",
                    IsPublished = true,
                    IsAnnouncement = false,
                    Popularity = rnd.Next(0, 50),
                    TagsCsv = (rnd.NextDouble() > 0.5 ? "free," : "") +
                              (rnd.NextDouble() > 0.6 ? "family," : "") +
                              $"ward-{rnd.Next(1, 10)}"
                };

                Index(e);
                AppendToDisk(e);
            }

            // ---- 3 drafts for demo publish
            for (int i = 0; i < 3; i++)
            {
                var e = new EventItem
                {
                    Title = $"(Draft) New Community Meeting {i + 1}",
                    Category = EventCategory.CommunityMeetings,
                    Summary = "Awaiting approval.",
                    StartsAt = now.AddDays(7 + i),
                    EndsAt = now.AddDays(7 + i).AddHours(1),
                    Venue = "Civic Centre",
                    IsPublished = false,
                    IsAnnouncement = false
                };
                _submissionQueue.Enqueue(e);
                _byId[e.Id] = e;
                AppendToDisk(e);
            }

            // ---- 4 published announcements (visible in the rail)
            var announce = new (string Title, string Summary, DateTime Start, string Venue)[]
            {
                ("Planned Electricity Outage – Ward 3 (08:00–12:00)", "Maintenance at Substation W3. Please treat lines as live.", now.AddDays(2), "Ward 3"),
                ("Water Pressure Low – Reservoir A (Tonight)",        "Valve replacement will affect surrounding areas from 21:00.", now.AddDays(1), "Reservoir A"),
                ("Road Closure – Smith St (Sat 06:00–18:00)",         "Traffic diverted via Pine Ave. Use alternative routes.",      now.AddDays(5), "Smith Street"),
                ("Severe Weather Watch – Coastal Wards",              "Strong winds expected. Secure loose items.",                  now,             "Coastal Region")
            };

            foreach (var a in announce)
            {
                var e = new EventItem
                {
                    Title = a.Title,
                    Category = EventCategory.DisasterAlerts, // you can change to a dedicated Announcements category if you add one
                    Summary = a.Summary,
                    StartsAt = a.Start,
                    EndsAt = a.Start.AddHours(2),
                    Venue = a.Venue,
                    IsPublished = true,
                    IsAnnouncement = true,
                    TagsCsv = "notice,official"
                };
                Index(e);
                AppendToDisk(e);
            }
        }
    }
}
