using Microsoft.AspNetCore.Mvc;
using MunicipalServicesMvc.Models;
using MunicipalServicesMvc.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MunicipalServicesMvc.Controllers
{
    public class IssuesController : Controller
    {
        private readonly IssueRepository _repo;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<IssuesController> _logger;

        public IssuesController(IssueRepository repo, IWebHostEnvironment env, ILogger<IssuesController> logger)
        {
            _repo = repo;
            _env = env;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var items = _repo.All(); // IEnumerable via linked list
            return View(items);
        }

        [HttpGet]
        public IActionResult Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();
            var item = _repo.FindByIdFast(id) ?? _repo.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public IActionResult Create() => View(new IssueReport());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IssueReport model, IFormFile? mediaFile)
        {
            // Pre-validation: model binder will set model.Ward when posted as enum
            // Combine ward into location if appropriate
            if (model.Ward.HasValue && model.Ward != Ward.Unknown && model.Ward != Ward.Other)
            {
                var wardText = model.Ward.Value.ToString(); // e.g., "Ward1"
                if (string.IsNullOrWhiteSpace(model.Location))
                {
                    model.Location = wardText;
                }
                else if (!model.Location.Contains(wardText, StringComparison.OrdinalIgnoreCase))
                {
                    model.Location = $"{wardText} - {model.Location}";
                }
            }

            // Server-side validation: final location must be >= 3 chars OR ward explicitly set to a named ward
            var normalized = ValidationHelpers.NormalizeLocation(model.Location);
            if (string.IsNullOrWhiteSpace(normalized) && (!model.Ward.HasValue || model.Ward == Ward.Unknown || model.Ward == Ward.Other))
            {
                ModelState.AddModelError("Location", "Please select a ward or provide a valid location (at least 3 characters).");
            }

            if (!ModelState.IsValid)
            {
                TempData["Err"] = "Please fix validation errors.";
                return View(model);
            }

            try
            {
                if (mediaFile != null && mediaFile.Length > 0)
                {
                    if (!ValidationHelpers.IsSafeFileName(mediaFile.FileName))
                    {
                        ModelState.AddModelError(nameof(model.MediaPath), "Unsupported file type. Use .jpg, .png or .pdf");
                        return View(model);
                    }

                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);

                    var safeExt = Path.GetExtension(mediaFile.FileName);
                    var safeName = $"{model.Id}{safeExt}";
                    var destPath = Path.Combine(uploads, safeName);

                    await using var fs = new FileStream(destPath, FileMode.Create);
                    await mediaFile.CopyToAsync(fs);

                    model.MediaPath = $"/uploads/{safeName}";
                    TempData["Ok"] = "File uploaded.";
                }

                // Normalise & store
                model.Location = ValidationHelpers.NormalizeLocation(model.Location);
                model.CreatedAt = DateTime.Now;
                model.Status = "Received";

                _repo.Add(model);

                TempData["Ok"] = $"Report saved. Reference: {model.Id}";
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create issue");
                TempData["Err"] = "Unexpected error saving your report.";
                return View(model);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Advance(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();
            _repo.AdvanceStatus(id);
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
