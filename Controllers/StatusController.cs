using Microsoft.AspNetCore.Mvc;
using MunicipalServicesMvc.Services;
using MunicipalServicesMvc.Models;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesMvc.Controllers
{
    public class StatusController : Controller
    {
        private readonly ServiceStatusManager _status;
        private readonly IssueRepository _issues;

        public StatusController(ServiceStatusManager status, IssueRepository issues)
        {
            _status = status;
            _issues = issues;
        }

        // GET: /Status/Index
        public IActionResult Index(string? clusterSeedId = null)
        {
            // 1) Priority queue view
            var topUrgent = _status.TopUrgent(10).ToList();

            // 2) Date "tree" (SortedDictionary)
            var timeline = _status.BuildTimelineIndex();

            // 3) Ward graph + optional cluster from a seed
            var graph = _status.BuildWardGraph();

            // neighbour counts for each node (for the "N related" badge)
            var neighbourCounts = graph.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Count,
                System.StringComparer.OrdinalIgnoreCase
            );

            // selected cluster (if a seed id is provided)
            List<string> cluster = new();
            if (!string.IsNullOrWhiteSpace(clusterSeedId))
            {
                cluster = _status.ClusterFrom(clusterSeedId, graph);
            }

            // 4) id -> IssueReport map (DE-DUPED to avoid duplicate-key exceptions)
            var idMap = _issues.All()
                .GroupBy(i => i.Id, System.StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), System.StringComparer.OrdinalIgnoreCase);

            // pass to view
            ViewData["TopUrgent"] = topUrgent;
            ViewData["Timeline"] = timeline;
            ViewData["Graph"] = graph;
            ViewData["ClusterIds"] = cluster;
            ViewData["IdMap"] = idMap;
            ViewData["NeighbourCounts"] = neighbourCounts;

            return View();
        }

        // Helper: forward to Issues/Details
        public IActionResult Issue(string id)
        {
            return RedirectToAction("Details", "Issues", new { id });
        }
    }
}
