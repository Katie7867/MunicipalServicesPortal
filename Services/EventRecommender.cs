using Microsoft.AspNetCore.Http;
using MunicipalServicesMvc.Models;
using System.Text.Json;

namespace MunicipalServicesMvc.Services
{
    /// <summary>Interest + recency + popularity + diversity with time decay.
    /// Tracks searches and clicks in-session to build simple recommendation signals.</summary>
    public sealed class EventRecommender
    {
        private readonly ISession _session;
        private const string KEY = "EVT_INT_SCORES";
        private const string LAST = "EVT_LAST_VIEWED";
        private const string SEARCHES = "EVT_SEARCHES";

        // In-session dictionaries (simple JSON via Session)
        private Dictionary<string, double> _interest = new(StringComparer.OrdinalIgnoreCase);
        private Queue<string> _lastViewed = new();
        private Queue<string> _recentSearches = new();

        public EventRecommender(IHttpContextAccessor accessor)
        {
            _session = accessor.HttpContext!.Session;
            Load();
        }

        /// <summary>
        /// Has the recommender observed any user signals yet?
        /// Returns true if there's any meaningful data recorded (search/click/interest).
        /// </summary>
        public bool HasSignals()
        {
            // Consider a small epsilon to avoid floating point false positives.
            if (_recentSearches.Count > 0) return true;
            if (_lastViewed.Count > 0) return true;
            if (_interest.Values.Any(v => Math.Abs(v) > 1e-6)) return true;
            return false;
        }

        /// <summary>
        /// Called when user performs a search (text query). We record the query token(s)
        /// so we can boost categories that match recent searches.
        /// </summary>
        public void RecordSearch(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return;
            // store raw search (you could tokenise / normalise later)
            _recentSearches.Enqueue(query);
            while (_recentSearches.Count > 10) _recentSearches.Dequeue();

            // simple heuristic: if search contains a category name, bump it a little
            foreach (var cat in Enum.GetNames(typeof(EventCategory)))
            {
                if (query.Contains(cat, StringComparison.OrdinalIgnoreCase))
                    BumpCategory(cat, by: 0.5);
            }

            Save();
        }

        /// <summary>Called when user clicks an event detail; we record the category click strongly.</summary>
        public void RecordClickCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return;
            BumpCategory(category, by: 2.0);
        }

        /// <summary>Increment interest score for a category.</summary>
        public void BumpCategory(string category, double by = 1)
        {
            if (string.IsNullOrWhiteSpace(category)) return;
            if (!_interest.ContainsKey(category)) _interest[category] = 0;
            _interest[category] += by;

            _lastViewed.Enqueue(category);
            while (_lastViewed.Count > 20) _lastViewed.Dequeue();

            Save();
        }

        /// <summary>Apply small decay to interest scores over time (call occasionally).</summary>
        public void Decay()
        {
            foreach (var k in _interest.Keys.ToList())
                _interest[k] *= 0.96;
            Save();
        }

        /// <summary>
        /// Rank candidate events using interest (from session), recency, popularity, diversity penalty.
        /// Returns top N (take) ordered by Start date ascending (soonest first).
        /// </summary>
        public IEnumerable<EventItem> Rank(IEnumerable<EventItem> candidates, DateTime nowUtc, int take = 6)
        {
            var picks = new List<EventItem>(take); // only local list for selection
            var catCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var e in candidates)
            {
                var cat = e.Category.ToString();
                _interest.TryGetValue(cat, out var interest);

                var days = (e.StartsAt - nowUtc).TotalDays;
                var recency = (days >= 0 && days <= 14) ? ((14 - days) / 14.0) * 0.75 : 0.0;
                var logPop = Math.Log(1 + Math.Max(0, e.Popularity));

                catCounts.TryGetValue(cat, out var repeats);
                var diversityPenalty = 0.15 * repeats;

                var score = interest + recency + logPop - diversityPenalty;

                // greedy top-N insert
                if (picks.Count < take) picks.Add(e);
                else
                {
                    // replace worst if better
                    var worstIdx = 0; double worstScore = double.MaxValue;
                    for (int i = 0; i < picks.Count; i++)
                    {
                        var p = picks[i];
                        var pCat = p.Category.ToString();
                        _interest.TryGetValue(pCat, out var pInt);
                        var pDays = (p.StartsAt - nowUtc).TotalDays;
                        var pRec = (pDays >= 0 && pDays <= 14) ? ((14 - pDays) / 14.0) * 0.75 : 0.0;
                        var pScore = pInt + ((p.Popularity > 0) ? Math.Log(1 + p.Popularity) : 0) + pRec;
                        if (pScore < worstScore) { worstScore = pScore; worstIdx = i; }
                    }
                    if (score > worstScore) picks[worstIdx] = e;
                }

                catCounts[cat] = repeats + 1;
            }

            // final presentable ordering: soonest first
            return picks.OrderBy(e => e.StartsAt);
        }

        private void Load()
        {
            try
            {
                if (_session.TryGetValue(KEY, out var data))
                {
                    var dict = JsonSerializer.Deserialize<Dictionary<string, double>>(data);
                    if (dict != null) _interest = new Dictionary<string, double>(dict, StringComparer.OrdinalIgnoreCase);
                }
                if (_session.TryGetValue(LAST, out var ldata))
                {
                    var q = JsonSerializer.Deserialize<Queue<string>>(ldata);
                    if (q != null) _lastViewed = new Queue<string>(q);
                }
                if (_session.TryGetValue(SEARCHES, out var sdata))
                {
                    var s = JsonSerializer.Deserialize<Queue<string>>(sdata);
                    if (s != null) _recentSearches = new Queue<string>(s);
                }
            }
            catch
            {
                // ignore corrupt session state; start fresh
                _interest = new(StringComparer.OrdinalIgnoreCase);
                _lastViewed = new();
                _recentSearches = new();
            }
        }

        private void Save()
        {
            try
            {
                _session.Set(KEY, JsonSerializer.SerializeToUtf8Bytes(_interest));
                _session.Set(LAST, JsonSerializer.SerializeToUtf8Bytes(_lastViewed));
                _session.Set(SEARCHES, JsonSerializer.SerializeToUtf8Bytes(_recentSearches));
            }
            catch
            {
                // session storage may fail in some environments — ignore to keep app usable
            }
        }
    }
}
