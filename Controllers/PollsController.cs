using Microsoft.AspNetCore.Mvc;
using MuniLink.Models;

namespace MuniLink.Controllers
{
    public class PollsController : Controller
    {
        // In-memory storage for polls, responses, and suggestions
        private static readonly List<Poll> _polls = new();
        private static readonly List<PollResponse> _responses = new();
        private static readonly List<PollSuggestion> _suggestions = new();

        // Seed a poll with 6 questions (only once)
        // Reference: CodeProject, "ASP.NET Core: Building a Real-Time Online Poll System", 2016. Available at: https://www.codeproject.com/Articles/1115941/ASP-NET-Core-Building-a-Real-Time-Online-Poll-Sy-2
        static PollsController()
        {
            if (_polls.Count == 0)
            {
                var poll = new Poll
                {
                    Id = 1,
                    Title = "Community Municipal Services Poll",
                    Description = "Help us understand which services matter most to you.",
                    Questions = new List<string>
                    {
                        "Which municipal issue concerns you the most?",
                        "Which service should be improved first?",
                        "What frustrates you most about water services?",
                        "What is the biggest electricity-related problem?",
                        "How satisfied are you with waste management?",
                        "Which area of public safety needs the most focus?"
                    },
                    Options = new Dictionary<int, List<string>>()
                    {
                        { 0, new List<string> { "Water supply interruptions", "Electricity outages", "Road potholes", "Waste management", "Public safety", "Housing shortages" } },
                        { 1, new List<string> { "Water infrastructure", "Road repairs", "Electricity grid", "Sanitation and waste collection", "Community safety", "Parks & Recreation" } },
                        { 2, new List<string> { "Low pressure", "Frequent cuts", "Billing issues", "Poor maintenance" } },
                        { 3, new List<string> { "Load shedding", "Cable theft", "Unstable supply", "High costs" } },
                        { 4, new List<string> { "Very satisfied", "Somewhat satisfied", "Not satisfied", "Terrible" } },
                        { 5, new List<string> { "Crime prevention", "Emergency response", "Street lighting", "Community patrols" } }
                    },
                    Votes = new Dictionary<int, Dictionary<string, int>>()
                };

                // Initialize vote counters
                foreach (var qIndex in poll.Options.Keys)
                {
                    poll.Votes[qIndex] = poll.Options[qIndex].ToDictionary(opt => opt, opt => 0);
                }

                _polls.Add(poll);
            }
        }

        // GET: /Polls
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Polls/TakePoll/1
        public IActionResult TakePoll(int id = 1)
        {
            var poll = _polls.FirstOrDefault(p => p.Id == id);
            if (poll == null) return NotFound();

            return View(poll);
        }

        
        
        // Saves poll responses and updates vote counts
        // Reference: TutorialsTeacher, "Handling POST requests in ASP.NET Core", 2020. Available at: https://www.tutorialsteacher.com/mvc/post-method-in-aspnet-mvc
        [HttpPost]
        public IActionResult SubmitPoll(int pollId, Dictionary<int, string> answers)
        {
            var poll = _polls.FirstOrDefault(p => p.Id == pollId);
            if (poll == null || answers == null || answers.Count != poll.Questions.Count)
            {
                TempData["ErrorMessage"] = "Please answer all questions before submitting.";
                return RedirectToAction("TakePoll", new { id = pollId });
            }

            // Save response
            var response = new PollResponse
            {
                PollId = pollId,
                Answers = answers,
                SubmittedAt = DateTime.Now
            };
            _responses.Add(response);

            // Update votes
            foreach (var answer in answers)
            {
                int qIndex = answer.Key;
                string selectedOption = answer.Value;

                if (poll.Votes.ContainsKey(qIndex) && poll.Votes[qIndex].ContainsKey(selectedOption))
                {
                    poll.Votes[qIndex][selectedOption]++;
                }
            }

            TempData["SuccessMessage"] = "Thank you! Your responses have been recorded.";
            return RedirectToAction("Results", new { id = pollId });
        }

        // GET: /Polls/Results/1
        // Displays poll results for all users
        public IActionResult Results(int id)
        {
            var poll = _polls.FirstOrDefault(p => p.Id == id);
            if (poll == null) return NotFound();

            return View(poll);
        }

        // Page for submitting poll suggestions
        public IActionResult SuggestPoll()
        {
            return View();
        }

        // user Submit Suggestion
        [HttpPost]
        public IActionResult SubmitSuggestion(List<string> questions)
        {
            if (questions == null || questions.Count != 3 || questions.Any(q => string.IsNullOrWhiteSpace(q)))
            {
                TempData["ErrorMessage"] = "Please provide exactly 3 valid questions.";
                return RedirectToAction("Suggest");
            }

            var suggestion = new PollSuggestion
            {
                Id = _suggestions.Count + 1,
                Questions = questions.Where(q => !string.IsNullOrWhiteSpace(q)).ToList(),
                SubmittedAt = DateTime.Now
            };

            _suggestions.Add(suggestion);
            TempData["SuccessMessage"] = "Thank you! Your poll suggestions have been submitted.";
            return RedirectToAction("Index");
        }

        // view suggestions (for admin/future use)
        public IActionResult Suggestions()
        {
            return View(_suggestions);
        }
    }
}
