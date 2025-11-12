using System;
using System.Collections.Generic;
using System.Linq;
using MunicipalServicesMvc.Models;

namespace MunicipalServicesMvc.Services
{
    /// <summary>
    /// Provides data-structure backed views over IssueRepository:
    /// - Priority queue (urgency)
    /// - SortedDictionary by date (timeline / tree-like)
    /// - Graph of issues by ward/location (adjacency list) for clustering
    /// </summary>
    public sealed class ServiceStatusManager
    {
        private readonly IssueRepository _issues;

        // Status priority: smaller = higher urgency (served earlier)
        private static readonly Dictionary<string, int> _statusPriority = new(StringComparer.OrdinalIgnoreCase)
        {
            {"Received", 3},
            {"Assigned", 2},
            {"InProgress", 1},
            {"Resolved", 4}
        };

        public ServiceStatusManager(IssueRepository issues)
        {
            _issues = issues;
        }

        /// <summary>
        /// Return top N issues by urgency (status priority then oldest created first).
        /// Uses PriorityQueue for selection.
        /// </summary>
        public IEnumerable<IssueReport> TopUrgent(int take = 10)
        {
            var pq = new PriorityQueue<IssueReport, (int priority, DateTime created)>();

            foreach (var r in _issues.All())
            {
                var pr = _statusPriority.TryGetValue(r.Status, out var p) ? p : 5;
                // PriorityQueue in .NET orders by smallest priority first.
                pq.Enqueue(r, (pr, r.CreatedAt));
            }

            var outList = new List<IssueReport>();
            while (pq.Count > 0 && outList.Count < take)
            {
                outList.Add(pq.Dequeue());
            }
            return outList;
        }

        /// <summary>
        /// Build a timeline index: SortedDictionary<DateOnly, List<IssueReport>>
        /// Acts like a tree keyed by date for fast date-range operations.
        /// </summary>
        public SortedDictionary<DateOnly, List<IssueReport>> BuildTimelineIndex()
        {
            var dict = new SortedDictionary<DateOnly, List<IssueReport>>();
            foreach (var r in _issues.All())
            {
                var d = DateOnly.FromDateTime(r.CreatedAt);
                if (!dict.TryGetValue(d, out var list))
                {
                    list = new List<IssueReport>();
                    dict[d] = list;
                }
                list.Add(r);
            }
            return dict;
        }

        /// <summary>
        /// Build a simple graph where nodes are issue IDs and edges exist if
        /// issues share a ward/keyword in Location (simple heuristic).
        /// Returns adjacency list mapping id -> neighbour ids.
        /// </summary>
        public Dictionary<string, HashSet<string>> BuildWardGraph()
        {
            // 1) Deduplicate by Id — keep latest version of each issue
            var all = _issues.All()
                             .GroupBy(r => r.Id, StringComparer.OrdinalIgnoreCase)
                             .Select(g => g.Last())
                             .ToList();

            var map = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            // 2) Pre-normalize location tokens
            var locationTokens = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in all)
                locationTokens[r.Id] = TokenizeLocation(r.Location);

            // 3) Ensure every node exists
            foreach (var a in all)
                map[a.Id] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 4) Naive O(n^2) pairwise comparison (fine for demo data)
            for (int i = 0; i < all.Count; i++)
            {
                var A = all[i];
                var tA = locationTokens[A.Id];

                for (int j = i + 1; j < all.Count; j++)
                {
                    var B = all[j];
                    var tB = locationTokens[B.Id];

                    // connect if any token overlaps (e.g., "Ward 3", "Smith Street")
                    if (tA.Intersect(tB).Any())
                    {
                        map[A.Id].Add(B.Id);
                        map[B.Id].Add(A.Id);
                    }
                }
            }

            return map;
        }

        private static HashSet<string> TokenizeLocation(string? loc)
        {
            if (string.IsNullOrWhiteSpace(loc))
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var cleaned = loc.ToLowerInvariant()
                             .Replace(",", " ")
                             .Replace(".", " ")
                             .Replace("-", " ");
            var tokens = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                .Where(s => s.Length > 1)
                                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            return tokens;
        }

        /// <summary>
        /// Find connected cluster (IDs) starting from a seed issue id via BFS.
        /// </summary>
        public List<string> ClusterFrom(string seedId, Dictionary<string, HashSet<string>> graph)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(seedId) || !graph.ContainsKey(seedId))
                return result;

            var q = new Queue<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            q.Enqueue(seedId);
            seen.Add(seedId);

            while (q.Count > 0)
            {
                var cur = q.Dequeue();
                result.Add(cur);

                foreach (var nb in graph[cur])
                {
                    if (!seen.Contains(nb))
                    {
                        seen.Add(nb);
                        q.Enqueue(nb);
                    }
                }
            }

            return result;
        }
    }
}
