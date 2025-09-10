using Microsoft.AspNetCore.Mvc;
using MunicipalServicesMvc.Models;
using MunicipalServicesMvc.Services;
using MunicipalServicesMvc.Extensions;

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
            var item = _repo.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public IActionResult Create() => View(new IssueReport());

     // [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(IssueReport model, IFormFile? mediaFile)
        {
            if (!ModelState.IsValid)
            {
                TempData["Err"] = "Please fix validation errors.";
                return View(model);
            }

            try
            {
                if (mediaFile != null && mediaFile.Length > 0)
                {
                    if (!Models.ValidationHelpers.IsSafeFileName(mediaFile.FileName))
                    {
                        ModelState.AddModelError(nameof(model.MediaPath), "Unsupported file type. Use .jpg, .png or .pdf");
                        return View(model);
                    }

                    var uploads = Path.Combine(_env.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploads);

                    // store with safe file name
                    var safeName = $"{model.Id}{Path.GetExtension(mediaFile.FileName)}";
                    var destPath = Path.Combine(uploads, safeName);

                    await using var fs = new FileStream(destPath, FileMode.Create);
                    await mediaFile.CopyToAsync(fs);

                    model.MediaPath = $"/uploads/{safeName}";
                    TempData.AddOk("File uploaded.");
                }

                // Engagement hook: default status Received; show SLA note on Details page
                model.Status = "Received";
                _repo.Add(model);


                TempData["Ok"] = $"File uploaded.|Report saved.|Reference: {model.Id}";
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create issue");
                TempData["Err"] = "Unexpected error saving your report.";
                return View(model);
            }
        }

        // Demo-only endpoint to simulate status progress (optional button on Details)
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
    
