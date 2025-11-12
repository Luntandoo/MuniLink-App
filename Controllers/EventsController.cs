using Microsoft.AspNetCore.Mvc;
using MuniLink.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace MuniLink.Controllers
{
    public class EventsController : Controller
    {
        private readonly EventService _eventService;
        private const string SessionSearchHistoryKey = "SearchHistory"; // stores JSON array of last N categories
        private const int MaxHistoryEntries = 5;
        private const int RequiredRepeatCount = 3; // require 3 same-category hits in last 5 searches

        public EventsController(EventService eventService)
        {
            _eventService = eventService;
        }

        public IActionResult Index()
        {
            var upcomingEvents = _eventService.GetUpcomingEvents();
            ViewBag.Categories = _eventService.GetCategories();
            return View(upcomingEvents);
        }

        [HttpGet]
        public IActionResult Search(string? category, DateTime? date)
        {
            // Record the category in session-based per-user history (only if a category was provided)
            if (!string.IsNullOrWhiteSpace(category))
            {
                UpdateSessionSearchHistory(category.Trim());
            }

            // Perform the search
            var results = _eventService.SearchEvents(category, date);
            ViewBag.Categories = _eventService.GetCategories();
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedDate = date;

            // Determine if we should show recommendations:
            // - There must be at least one search (session history present)
            // - And a category must appear >= RequiredRepeatCount times in the last MaxHistoryEntries
            var history = GetSessionSearchHistory();
            var frequentCategory = GetFrequentCategoryFromHistory(history);

            if (!string.IsNullOrWhiteSpace(frequentCategory))
            {
                // Recommend only events from that most frequent category
                ViewBag.RecommendedEvents = _eventService.GetRecommendations(frequentCategory, 3);
                ViewBag.RecommendationReason = $"Because you frequently searched for '{frequentCategory}'";
            }
            else
            {
                // No recommendations (either not enough history or no repeated category)
                ViewBag.RecommendedEvents = null;
                ViewBag.RecommendationReason = null;
            }

            return View("Index", results);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Feedback(int? eventId, bool helpful)
        {
            if (eventId.HasValue)
                _eventService.RecordEventFeedback(eventId.Value, helpful);

            TempData["FeedbackMessage"] = helpful
                ? "Thanks — your feedback was recorded (helpful)."
                : "Thanks — your feedback was recorded.";

            // After feedback, return the user to the last search (if any) so recommendations remain consistent
            var lastCategory = HttpContext.Session.GetString("LastSearchCategory");
            var lastDateStr = HttpContext.Session.GetString("LastSearchDate");
            DateTime? lastDate = null;
            if (!string.IsNullOrEmpty(lastDateStr) && DateTime.TryParse(lastDateStr, out var parsed))
                lastDate = parsed;

            if (!string.IsNullOrEmpty(lastCategory) || lastDate.HasValue)
                return RedirectToAction("Search", new { category = lastCategory, date = lastDate });

            return RedirectToAction("Index");
        }

        // -------------------------
        // Session helper methods
        // -------------------------
        private void UpdateSessionSearchHistory(string category)
        {
            var history = GetSessionSearchHistory();

            // Append this new search category
            history.Add(category);

            // Keep only the last MaxHistoryEntries
            if (history.Count > MaxHistoryEntries)
                history = history.Skip(history.Count - MaxHistoryEntries).ToList();

            // Persist
            HttpContext.Session.SetString(SessionSearchHistoryKey, JsonSerializer.Serialize(history));

            // Also store as last search (used after feedback redirect)
            HttpContext.Session.SetString("LastSearchCategory", category);
        }

        private List<string> GetSessionSearchHistory()
        {
            var json = HttpContext.Session.GetString(SessionSearchHistoryKey);
            if (string.IsNullOrWhiteSpace(json))
                return new List<string>();
            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch
            {
                // If deserialize fails for any reason, return empty history (recover gracefully)
                return new List<string>();
            }
        }

        // Returns the category that appears >= RequiredRepeatCount times in history (or null)
        private string? GetFrequentCategoryFromHistory(List<string> history)
        {
            if (history == null || history.Count < RequiredRepeatCount)
                return null;

            // count occurrences using OrdinalIgnoreCase for correctness
            var grouped = history
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .GroupBy(s => s.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Category)
                .ToList();

            var top = grouped.FirstOrDefault();
            if (top == null) return null;

            return top.Count >= RequiredRepeatCount ? top.Category : null;
        }
    }
}
