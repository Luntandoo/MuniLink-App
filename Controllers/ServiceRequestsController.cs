using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MuniLink.Models;
using MuniLink.Services;

namespace MuniLink.Controllers
{
    /// <summary>
    /// Controller for Service Request Status (Part 3).
    /// Handles viewing and tracking of municipal service requests.
    /// </summary>
    public class ServiceRequestsController : Controller
    {
        private readonly ServiceRequestManager _requestManager;

        // Constructor injection — ServiceRequestManager must be registered as singleton
        public ServiceRequestsController(ServiceRequestManager requestManager)
        {
            _requestManager = requestManager;
        }

        /// <summary>
        /// GET: /ServiceRequests/Status
        /// Displays service request status page.
        /// Supports optional ID lookup via query string: ?id=ABC123
        /// </summary>
        public IActionResult Status(string? id = null)
        {
            // Seed initial 10 demo records if not already present
            if (!_requestManager.GetAllRequests().Any())
            {
                SeedSampleData();
            }

            // Always ensure we have at least 10 seed records (if user has added new requests, don't duplicate)
            if (_requestManager.GetAllRequests().Count() < 10)
            {
                SeedSampleData();
            }

            var model = new ServiceRequestStatusViewModel
            {
                RequestId = id ?? string.Empty,
                AllRequests = _requestManager.GetAllRequests().ToList()
            };

            // Search logic: if ID is entered, show only that request
            if (!string.IsNullOrWhiteSpace(id))
            {
                var found = _requestManager.GetByRequestId(id);
                if (found != null)
                {
                    model.Request = found;
                    model.TopUrgentRequests = new List<ServiceRequest> { found };
                }
                else
                {
                    model.TopUrgentRequests = new List<ServiceRequest>();
                }
            }
            else
            {
                // Default view: show all requests
                model.TopUrgentRequests = model.AllRequests
                    .OrderBy(r => r.Priority)
                    .ThenByDescending(r => r.SubmittedAt)
                    .Take(15)
                    .ToList();
            }

            model.RequestClusters = _requestManager.GetRequestClusters();

            return View(model);
        }


        // Helper: Add sample data so the page isn't empty during testing
        private void SeedSampleData()
        {
            var requests = new[]
            {
        new ServiceRequest { Title = "Street Light Out", Description = "Corner of Main & 5th", Location = "Downtown", Category = "Electricity", Priority = 2, Latitude = -26.2041, Longitude = 28.0473 },
        new ServiceRequest { Title = "Pothole on Road", Description = "Large pothole causing accidents", Location = "Sandton", Category = "Roads", Priority = 1, Latitude = -26.1078, Longitude = 28.0561 },
        new ServiceRequest { Title = "Water Leak", Description = "Gushing water from main pipe", Location = "Soweto", Category = "Water", Priority = 1, Latitude = -26.2312, Longitude = 27.9907 },
        new ServiceRequest { Title = "Overflowing Bin", Description = "Bin hasn't been emptied in 2 weeks", Location = "Alexandra", Category = "Waste", Priority = 3, Latitude = -26.1440, Longitude = 28.1064 },
        new ServiceRequest { Title = "Water Leak (Nearby)", Description = "Another leak close by", Location = "Soweto West", Category = "Water", Priority = 2, Latitude = -26.2320, Longitude = 27.9910 },
        new ServiceRequest { Title = "Broken Traffic Signal", Description = "Traffic light stuck on red", Location = "Midrand", Category = "Electricity", Priority = 1, Latitude = -26.0761, Longitude = 28.1234 },
        new ServiceRequest { Title = "Graffiti on Wall", Description = "Graffiti on main street wall", Location = "Rosebank", Category = "Public Safety", Priority = 3, Latitude = -26.1357, Longitude = 28.0567 },
        new ServiceRequest { Title = "Blocked Drain", Description = "Drain causing street flooding", Location = "Sandton", Category = "Waste", Priority = 2, Latitude = -26.1078, Longitude = 28.0561 },
        new ServiceRequest { Title = "Water Pressure Low", Description = "Water pressure very low in building", Location = "Bryanston", Category = "Water", Priority = 2, Latitude = -26.0523, Longitude = 28.0345 },
        new ServiceRequest { Title = "Missing Manhole Cover", Description = "Manhole cover missing on corner", Location = "Johannesburg Central", Category = "Roads", Priority = 1, Latitude = -26.2041, Longitude = 28.0473 }
    };

            // Assign random status to each request
            var statuses = new[] { "Pending", "In Progress", "Approved", "Rejected" };
            var random = new Random();

            foreach (var req in requests)
            {
                req.Status = statuses[random.Next(statuses.Length)];
                _requestManager.AddRequest(req);
            }
        }


        // GET: /ServiceRequests
        public IActionResult Index()
        {
            return View();
        }

        // GET: /ServiceRequests/Create
        public IActionResult Create()
        {
            // Provide a model instance so hidden numeric fields (Latitude/Longitude etc.)
            // render with default values instead of blank strings.
            var model = new ServiceRequest(); // this uses the defaults in the model constructor
            return View(model);
        }




        // POST: /ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceRequest request)
        {
            // Guard: if hidden numeric fields somehow came in as default 0 or invalid,
            // ensure safe defaults before full business logic runs.
            if (request == null)
                return BadRequest();

            if (request.Priority < 1 || request.Priority > 3)
                request.Priority = 2;
            if (request.Latitude == 0 && request.Longitude == 0)
            {
                // set to sensible defaults if needed
                request.Latitude = -26.2041;
                request.Longitude = 28.0473;
            }

            if (ModelState.IsValid)
            {
                request.RequestId = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                request.SubmittedAt = DateTime.UtcNow;
                if (string.IsNullOrEmpty(request.Status))
                    request.Status = "Submitted";

                _requestManager.AddRequest(request);
                return RedirectToAction("SubmissionSuccess", new { id = request.RequestId });
            }

            // Return view with the request so the form will be re-rendered with values and validation messages
            return View(request);
        }


        // GET: /ServiceRequests/SubmissionSuccess?id=ABC123
        public IActionResult SubmissionSuccess(string id)
        {
            var request = _requestManager.GetByRequestId(id);
            if (request == null)
                return NotFound();

            return View(request);
        }


        public IActionResult Analytics()
        {
            var all = _requestManager.GetAllRequests();
            var clusters = _requestManager.GetRequestClusters();

            var model = new ServiceRequestAnalyticsViewModel
            {
                TotalRequests = all.Count,
                HighPriorityCount = all.Count(r => r.Priority == 1),
                ResolvedCount = all.Count(r => r.Status == "Resolved"),
                ByCategory = all.GroupBy(r => r.Category)
                                .ToDictionary(g => g.Key, g => g.Count()),
                ClusterCount = clusters.Count(c => c.Count > 1),
                TopClusterSize = clusters.Where(c => c.Count > 1).Max(c => c.Count)
            };

            return View(model);
        }
    }
}
