using Microsoft.AspNetCore.Mvc;
using MunicipalServicesMvc.DataStructures;
using MunicipalServicesMvc.Models;
using MunicipalServicesMvc.Services;

namespace MunicipalServicesMvc.Controllers
{
    public class EventsController : Controller
    {
        private readonly EventsRepository _repo;
        private readonly EventRecommender _reco;

        public EventsController(EventsRepository repo, EventRecommender reco)
        {
            _repo = repo; _reco = reco;
        }

        [HttpGet]
        public IActionResult Index(string? q, string? category, DateTime? from, DateTime? to,
                           string? sort = "date", string? dir = "asc", bool showAll = false)
        {
            if (from.HasValue && to.HasValue && from > to)
            { (from, to) = (to, from); TempData["Err"] = "Your date range was inverted, so we swapped it."; }

            // If the user hasn't applied any filters/queries and didn't ask for showAll,
            // show a small Upcoming list (demo-friendly) instead of the full dataset.
            var hasFilters = !string.IsNullOrWhiteSpace(q) ||
                             !string.IsNullOrWhiteSpace(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase) ||
                             from.HasValue || to.HasValue || (sort != null && sort != "date") ||
                             string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase) ||
                             showAll;

            IEnumerable<EventItem> items;
            bool showingUpcoming = false;

            if (!hasFilters)
            {
                // no filters: show upcoming (small snapshot) so page doesn't overwhelm or look like it forced a search
                items = _repo.Upcoming(take: 6);
                showingUpcoming = true;
            }
            else
            {
                // when filters exist (or user clicked showAll) run full search
                items = _repo.Search(q, category, from, to, sort);
                if (string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase))
                    items = items.Reverse();
            }

            // Record search for recommender learning (only when user actually searched)
            if (!string.IsNullOrWhiteSpace(q))
            {
                _reco.RecordSearch(q);
            }

            if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase))
                _reco.BumpCategory(category);

            // Only compute recommendations if the recommender has observed user signals
            List<EventItem> recommended = new();
            if (_reco.HasSignals())
            {
                var all = _repo.Search(null, null, null, null, "date");
                recommended = _reco.Rank(all, DateTime.UtcNow, take: 5).ToList();
            }

            var vm = new EventsIndexVm
            {
                Q = q,
                Category = category,
                From = from,
                To = to,
                Sort = sort,
                Dir = dir,
                Items = items.ToList(),
                Categories = _repo.Categories().OrderBy(s => s).ToList(),
                Announcements = _repo.LatestAnnouncements(6).ToList(),
                Recommended = recommended,
                ShowingUpcoming = showingUpcoming
            };
            return View(vm);
        }

        // Demo publish button
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult PublishNext()
        {
            var added = _repo.PublishNextFromQueue();
            TempData[added is null ? "Err" : "Ok"] =
                added is null ? "No scheduled drafts to publish." :
                $"Published: {added.Title} ({added.StartsAt:dd MMM}).";
            return RedirectToAction(nameof(Index));
        }

        // Optional demo submit page (GET/POST) so /Events/Submit isn’t 404
        [HttpGet] public IActionResult Submit() => View(new EventItem { StartsAt = DateTime.UtcNow.AddDays(3), EndsAt = DateTime.UtcNow.AddDays(3).AddHours(1) });

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Submit(EventItem model)
        {
            if (!ModelState.IsValid) return View(model);
            _repo.EnqueueSubmission(model); // goes to drafts queue
            TempData["Ok"] = "Your item was queued for review.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Announcements()
        {
            // re-use repository method that returns latest announcements
            var announcements = _repo.LatestAnnouncements(12).ToList(); // show up to 12
            return View(announcements);
        }

        // Details action (show event details and record user click (popularity + recommender))
        [HttpGet]
        public IActionResult Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();
            var item = _repo.Find(id);
            if (item == null) return NotFound();

            // increment popularity (repo persists NDJSON)
            _repo.IncrementPopularity(item.Id);

            // record category click for recommender
            _reco.RecordClickCategory(item.Category.ToString());

            return View(item);
        }
    }

    public class EventsIndexVm
    {
        public string? Q { get; set; }
        public string? Category { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? Sort { get; set; }
        public string? Dir { get; set; }
        public List<EventItem> Items { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public List<EventItem> Announcements { get; set; } = new();
        public List<EventItem> Recommended { get; set; } = new();
        // NEW: indicate whether we're showing the small upcoming list
        public bool ShowingUpcoming { get; set; } = false;
    }
}




//Code attribution
/*
References (IIE Harvard Anglia Style)

Bootstrap, 2024. Bootstrap v5 Documentation. [computer program] Available at: https://getbootstrap.com/
 [Accessed 16 October 2025].

Bootstrap Icons, 2024. Bootstrap Icons. [icon set] Available at: https://icons.getbootstrap.com/
 [Accessed 16 October 2025].

EThekwini Municipality, 2025. Official EThekwini Municipality Branding & Logo. [image] Available at: https://www.durban.gov.za/
 [Accessed 16 October 2025].

GitHub – dotnet, 2024. aspnet/AspNetCore [source code]. GitHub. Available at: https://github.com/dotnet/aspnetcore
 [Accessed 16 October 2025].

jQuery Foundation, 2024. jQuery (v3.x). [computer program] Available at: https://jquery.com/
 [Accessed 16 October 2025].

Microsoft, 2024. ASP.NET Core MVC Documentation. [online] Available at: https://learn.microsoft.com/aspnet/core/mvc/
 [Accessed 16 October 2025].

Microsoft, 2024. PriorityQueue<TElement,TPriority> Class. [online] Available at: https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2
 [Accessed 16 October 2025].

Microsoft, 2024. SortedDictionary<TKey,TValue> Class. [online] Available at: https://learn.microsoft.com/dotnet/api/system.collections.generic.sorteddictionary-2
 [Accessed 16 October 2025].

Skeet, J. (Jon Skeet), 2011. ‘How does string.Equals perform with StringComparison?’. Stack Overflow, 12 June 2011. Available at: https://stackoverflow.com/questions/4660142/
 [Accessed 16 October 2025].

Stack Overflow, 2023. ‘C# JSON serialization and deserialization best practices.’ Stack Overflow, 18 August 2023. Available at: https://stackoverflow.com/questions/18713233/
 [Accessed 16 October 2025].References (IIE Harvard Anglia Style)

Bootstrap, 2024. Bootstrap v5 Documentation. [computer program] Available at: https://getbootstrap.com/
 [Accessed 16 October 2025].

Bootstrap Icons, 2024. Bootstrap Icons. [icon set] Available at: https://icons.getbootstrap.com/
 [Accessed 16 October 2025].

EThekwini Municipality, 2025. Official EThekwini Municipality Branding & Logo. [image] Available at: https://www.durban.gov.za/
 [Accessed 16 October 2025].

GitHub – dotnet, 2024. aspnet/AspNetCore [source code]. GitHub. Available at: https://github.com/dotnet/aspnetcore
 [Accessed 16 October 2025].

jQuery Foundation, 2024. jQuery (v3.x). [computer program] Available at: https://jquery.com/
 [Accessed 16 October 2025].

Microsoft, 2024. ASP.NET Core MVC Documentation. [online] Available at: https://learn.microsoft.com/aspnet/core/mvc/
 [Accessed 16 October 2025].

Microsoft, 2024. PriorityQueue<TElement,TPriority> Class. [online] Available at: https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2
 [Accessed 16 October 2025].

Microsoft, 2024. SortedDictionary<TKey,TValue> Class. [online] Available at: https://learn.microsoft.com/dotnet/api/system.collections.generic.sorteddictionary-2
 [Accessed 16 October 2025].

Skeet, J. (Jon Skeet), 2011. ‘How does string.Equals perform with StringComparison?’. Stack Overflow, 12 June 2011. Available at: https://stackoverflow.com/questions/4660142/
 [Accessed 16 October 2025].

Stack Overflow, 2023. ‘C# JSON serialization and deserialization best practices.’ Stack Overflow, 18 August 2023. Available at: https://stackoverflow.com/questions/18713233/
 [Accessed 16 October 2025].
*/