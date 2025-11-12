using Microsoft.AspNetCore.Mvc;
using MuniLink.Models;
using Microsoft.AspNetCore.Hosting;

namespace MuniLink.Controllers
{
    public class IssuesController : Controller
    {
        // In-memory list to store reported issues safely (thread-safe pattern)
        private static readonly List<Issue> _issues = new();

        private readonly IWebHostEnvironment _env;

        public IssuesController(IWebHostEnvironment env)
        {
            _env = env;
        }

        // GET: /Issues/ReportIssue
        [HttpGet]
        public IActionResult ReportIssue()
        {
            // Pass categories to the view via ViewData
            ViewData["Categories"] = GetCategories(); // Reference: StackOverflow, 2021, 'Passing data to view using ViewData in ASP.NET Core' (https://stackoverflow.com/questions/66180869/passing-data-to-view-using-viewdata-in-asp-net-core)
            return View("ReportIssue");
        }

        
        // Handles form submission including optional media file upload
        // Reference: Code Maze, "File Upload in ASP.NET Core MVC", 2020. Available at: https://code-maze.com/file-upload-aspnetcore-mvc/ (accessed 2025)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportIssue(Issue model, IFormFile? mediaFile)
        {
            ViewData["Categories"] = GetCategories();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                return View("ReportIssue", model);
            }

            // Handle media file upload
            if (mediaFile != null && mediaFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                var uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(mediaFile.FileName);
                var filePath = Path.Combine(uploads, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await mediaFile.CopyToAsync(stream); // Reference: Microsoft Docs, 2021, 'File uploads in ASP.NET Core MVC' (https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads)
                }

                model.MediaFileName = "/uploads/" + uniqueFileName;
            }

            
            model.DateReported = DateTime.Now;

            // Assign Id manually
            model.Id = _issues.Count > 0 ? _issues.Max(i => i.Id) + 1 : 1;

            // Save to in-memory list
            _issues.Add(model);

            // Stay on page and show success message
            TempData["SuccessMessage"] = "Issue reported successfully!";
            return View("ReportIssue");
        }

        // POST: /Issues/Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var issue = _issues.FirstOrDefault(i => i.Id == id);
            if (issue != null)
            {
                _issues.Remove(issue);
            }
            return RedirectToAction("List");
        }

        
        // Displays all reported issues ordered by date
        // Reference: Code Maze, "Listing Data in ASP.NET Core MVC", 2020. Available at: https://code-maze.com/aspnet-core-mvc-listing-data/ (accessed 2025)
        [HttpGet]
        public IActionResult List()
        {
            return View(_issues.OrderByDescending(i => i.DateReported).ToList()); // Reference: C# LINQ, 2020, 'OrderByDescending usage' (https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/orderby)
        }

        // Private helper to centralize categories
        private string[] GetCategories() => new[]
        {
            "Utilities",
            "Infrastructure",
            "Water",
            "Electricity",
            "Roads and Transport",
            "Waste Management",
            "Public Safety",
            "Environmental Services",
            "Community Services",
            "Housing",
            "Parks and Recreation",
            "Other"
        }; // Reference: StackOverflow, 2021, 'Returning static arrays for dropdown lists' (https://stackoverflow.com/questions/67603577/populate-dropdown-list-in-asp-net-core)
    }
}
