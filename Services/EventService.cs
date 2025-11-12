// Services/EventService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using MuniLink.Models;
using MuniLink.DataStructures;

namespace MuniLink.Services
{
    public class EventService
    {
        // Sorted by date (ascending) - custom sorted dictionary
        private readonly SimpleSortedDictionary<DateTime, SimpleArray<Event>> _eventsByDate = new();

        // Unique categories
        private readonly SimpleSet<string> _categories = new();

        // Fast ID lookup
        private readonly SimpleHashMap<int, Event> _eventLookup = new();

        // Recent announcements (FIFO)
        private readonly SimpleQueue<Event> _recentAnnouncements = new();

        // Priority queue for featured events (lower number = higher priority)
        private readonly SimplePriorityQueue<Event, int> _featuredEvents = new();

        // Track last 5 searches (FIFO) using custom queue
        private readonly SimpleQueue<string> _searchHistory = new();

        public EventService()
        {
            SeedUpcomingEvents();
        }

        private void SeedUpcomingEvents()
        {
            var today = DateTime.Today;
            var events = new Event[]
            {
                new Event { Id = 1, Title = "Water Conservation Workshop", Description = "Learn practical ways to save water in your household. Hosted by Cape Town Water Department.", Date = today.AddDays(2), Time = new TimeSpan(10,0,0), Cost = 0m, Category = "Utilities", Location = "Cape Town Civic Centre", Priority = 1 },
                new Event { Id = 2, Title = "Youth Skills Development Programme", Description = "Free training in digital literacy and entrepreneurship for ages 18–35.", Date = today.AddDays(5), Time = new TimeSpan(9,0,0), Cost = 0m, Category = "Education", Location = "Khayelitsha Community Hall", Priority = 2 },
                new Event { Id = 3, Title = "Road Maintenance Notice – M12", Description = "Temporary road closure for pothole repairs. Expect delays between 9AM–3PM.", Date = today.AddDays(1), Time = new TimeSpan(9,0,0), Cost = 0m, Category = "Transport", Location = "M12 Highway, Johannesburg", Priority = 1 },
                new Event { Id = 4, Title = "Public Budget Consultation Meeting", Description = "Share your input on the 2025 municipal budget priorities.", Date = today.AddDays(7), Time = new TimeSpan(18,0,0), Cost = 0m, Category = "Government", Location = "Tshwane City Hall", Priority = 2 },
                new Event { Id = 5, Title = "Free Health Screening Camp", Description = "HIV testing, blood pressure, and diabetes screening. Walk-ins welcome.", Date = today.AddDays(3), Time = new TimeSpan(8,30,0), Cost = 0m, Category = "Health", Location = "Durban Primary Clinic", Priority = 1 },
                new Event { Id = 6, Title = "Waste Recycling Awareness Drive", Description = "Bring your recyclables and learn about the city’s new waste separation policy.", Date = today.AddDays(10), Time = new TimeSpan(9,0,0), Cost = 0m, Category = "Environment", Location = "Port Elizabeth Green Park", Priority = 3 },
                new Event { Id = 7, Title = "New Bus Route Launch – Route 112", Description = "Extended service to underserved areas. Free rides on launch day.", Date = today.AddDays(4), Time = new TimeSpan(7,30,0), Cost = 0m, Category = "Transport", Location = "Gauteng Provincial Transport Office", Priority = 2 },
                new Event { Id = 8, Title = "Traffic Light Upgrade Project", Description = "Smart traffic lights to reduce congestion in CBD.", Date = today.AddDays(6), Time = new TimeSpan(11,0,0), Cost = 0m, Category = "Transport", Location = "Johannesburg CBD", Priority = 3 }
            };

            foreach (var e in events)
            {
                // SortedDictionary: group by date
                if (!_eventsByDate.TryGetValue(e.Date, out var listForDate) || listForDate == null)
                {
                    listForDate = new SimpleArray<Event>();
                    _eventsByDate.AddOrUpdate(e.Date, listForDate);
                }
                listForDate.Add(e);

                // Set: unique categories
                _categories.Add(e.Category);

                // HashMap: fast ID lookup
                _eventLookup.AddOrUpdate(e.Id, e);

                // Queue: recent announcements (keep up to 10)
                _recentAnnouncements.Enqueue(e);
                if (_recentAnnouncements.Count > 10) _recentAnnouncements.Dequeue();

                // PriorityQueue: enqueue with priority
                _featuredEvents.Enqueue(e, e.Priority);
            }
        }

        public IEnumerable<Event> GetUpcomingEvents()
        {
            var today = DateTime.Today;
            var result = new SimpleArray<Event>();

            foreach (var date in _eventsByDate.Keys())
            {
                if (date >= today && _eventsByDate.TryGetValue(date, out var list))
                {
                    foreach (var ev in list) result.Add(ev);
                }
            }

            // sort by date and then title (simple in-place sort using array - small data sizes)
            var arr = result.ToArray();
            Array.Sort(arr, (a, b) =>
            {
                var c = a.Date.CompareTo(b.Date);
                return c != 0 ? c : string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
            });

            foreach (var e in arr) yield return e;
        }

        public IEnumerable<Event> SearchEvents(string? category, DateTime? date)
        {
            // perform linear scan across sorted dict; small data set assumed for coursework
            foreach (var dateKey in _eventsByDate.Keys())
            {
                if (date.HasValue && dateKey.Date != date.Value.Date) continue;
                if (_eventsByDate.TryGetValue(dateKey, out var list))
                {
                    foreach (var e in list)
                    {
                        if (!string.IsNullOrWhiteSpace(category))
                        {
                            if (string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase))
                                yield return e;
                        }
                        else
                        {
                            yield return e;
                        }
                    }
                }
            }
        }

        public SimpleSet<string> GetCategoriesSet() => _categories;

        // Expose categories as IEnumerable<string>
        public IEnumerable<string> GetCategories()
        {
            foreach (var c in _categories.Items()) yield return c;
        }

        // to count searches — keep in a small queue of last 5 strings (internally use SimpleQueue)
        public void RecordCategorySearch(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return;
            _searchHistory.Enqueue(category.Trim());
            // maintain only last 5
            while (_searchHistory.Count > 5) _searchHistory.Dequeue();
        }

        public string? GetMostFrequentCategory()
        {
            // count occurrences in the queue (simple O(n^2) but n <= 5)
            if (_searchHistory.Count == 0) return null;

            var arr = new List<string>();
            foreach (var s in _searchHistory) arr.Add(s);

            string best = null!;
            int bestCount = 0;
            for (int i = 0; i < arr.Count; i++)
            {
                int cnt = 0;
                for (int j = 0; j < arr.Count; j++) if (string.Equals(arr[i], arr[j], StringComparison.OrdinalIgnoreCase)) cnt++;
                if (cnt > bestCount || (cnt == bestCount && string.Compare(arr[i], best, StringComparison.OrdinalIgnoreCase) < 0))
                {
                    best = arr[i];
                    bestCount = cnt;
                }
            }

            return bestCount > 0 ? best : null;
        }

        // Recommendations - returns top N events for a given category
        public IEnumerable<Event> GetRecommendations(string category, int take = 3)
        {
            int yielded = 0;
            foreach (var ev in SearchEvents(category, null))
            {
                yield return ev;
                if (++yielded >= take) yield break;
            }
        }

        // Record feedback hook (store in a simple hash map of eventId->score or count)
        private readonly SimpleHashMap<int, int> _feedbackCounts = new();
        public void RecordEventFeedback(int eventId, bool helpful)
        {
            if (_feedbackCounts.TryGetValue(eventId, out var val))
            {
                _feedbackCounts.AddOrUpdate(eventId, val + (helpful ? 1 : -1));
            }
            else
            {
                _feedbackCounts.AddOrUpdate(eventId, helpful ? 1 : -1);
            }
        }
    }
}
