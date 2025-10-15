using Microsoft.AspNetCore.Http;
using MunicipalServicesMvc.Models;

namespace MunicipalServicesMvc.Services
{
    /// <summary>Interest + recency + popularity + diversity with time decay.</summary>
    public sealed class EventRecommender
    {
        private readonly ISession _session;
        private const string KEY = "EVT_INT_SCORES";
        private const string LAST = "EVT_LAST_VIEWED";

        // In-session dictionaries (simple JSON via Session)
        private Dictionary<string, double> _interest = new(StringComparer.OrdinalIgnoreCase);
        private Queue<string> _lastViewed = new();

        public EventRecommender(IHttpContextAccessor accessor)
        {
            _session = accessor.HttpContext!.Session;
            Load();
        }

        public void BumpCategory(string category, double by = 1)
        {
            if (!_interest.ContainsKey(category)) _interest[category] = 0;
            _interest[category] += by;

            _lastViewed.Enqueue(category);
            while (_lastViewed.Count > 20) _lastViewed.Dequeue();

            Save();
        }

        public void Decay()
        {
            foreach (var k in _interest.Keys.ToList())
                _interest[k] *= 0.96;
            Save();
        }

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
            if (_session.TryGetValue(KEY, out var data))
                _interest = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, double>>(data)!;
            if (_session.TryGetValue(LAST, out var ldata))
                _lastViewed = System.Text.Json.JsonSerializer.Deserialize<Queue<string>>(ldata)!;
        }

        private void Save()
        {
            _session.Set(KEY, System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(_interest));
            _session.Set(LAST, System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(_lastViewed));
        }
    }
}
