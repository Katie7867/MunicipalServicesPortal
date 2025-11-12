using MunicipalServicesMvc.DataStructures;
using MunicipalServicesMvc.Models;
using System.Text.Json;

namespace MunicipalServicesMvc.Services
{
    public sealed class IssueRepository
    {
        private readonly ReportLinkedList _store = new();
        private readonly string _savePath;
        private readonly object _gate = new();
        private readonly Dictionary<string, IssueReport> _byId = new(StringComparer.OrdinalIgnoreCase);

        public IssueRepository(string savePath)
        {
            _savePath = savePath;
            Directory.CreateDirectory(Path.GetDirectoryName(_savePath)!);
            LoadFromFile();
        }

        private void LoadFromFile()
        {
            if (!File.Exists(_savePath)) return;

            foreach (var line in File.ReadLines(_savePath))
            {
                try
                {
                    var r = JsonSerializer.Deserialize<IssueReport>(line);
                    if (r != null)
                    {
                        _store.AddFirst(r);
                        _byId[r.Id] = r;
                    };
                }
                catch { /* skip bad lines, keep going */ }
            }
        }

        public void Add(IssueReport report)
        {
            lock (_gate)
            {
                _store.AddFirst(report);
                _byId[report.Id] = report;
                File.AppendAllText(_savePath, JsonSerializer.Serialize(report) + Environment.NewLine);
            }
        }

        public IEnumerable<IssueReport> All()
        {
            // expose as forward iterator (no List/array)
            lock (_gate)
            {
                foreach (var r in _store.Forward()) yield return r;
            }
        }
        public IssueReport? FindByIdFast(string id)
        {
            lock (_gate)
            {
                return _byId.TryGetValue(id, out var r) ? r : null;
            }
        }

        public IssueReport? Find(string id)
        {
            lock (_gate) { return _store.FindById(id); }
        }

        // For demo: bump status to simulate lifecycle
        public void AdvanceStatus(string id)
        {
            lock (_gate)
            {
                var r = _store.FindById(id);
                if (r == null) return;
                r.Status = r.Status switch
                {
                    "Received" => "Assigned",
                    "Assigned" => "InProgress",
                    "InProgress" => "Resolved",
                    _ => r.Status
                };
                // append new line to log snapshot (simplest)
                File.AppendAllText(_savePath, JsonSerializer.Serialize(r) + Environment.NewLine);
            }
        }
    }
}
