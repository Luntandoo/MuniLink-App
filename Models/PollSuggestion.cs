using System;
using System.Collections.Generic;

namespace MuniLink.Models
{
    public class PollSuggestion
    {
        // Unique identifier for each poll suggestion
        public int Id { get; set; }
        public List<string> Questions { get; set; } = new List<string>();

        // Date and time when the suggestion was submitted
        // Reference: Stack Overflow, "C# DateTime usage", 2020. Available at: https://stackoverflow.com/questions/111508/how-to-get-current-datetime-in-c-sharp
        public DateTime SubmittedAt { get; set; }
    }
}
