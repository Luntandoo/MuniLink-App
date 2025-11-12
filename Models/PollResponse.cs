using System;
using System.Collections.Generic;

namespace MuniLink.Models
{
    public class PollResponse
    {
        // Identifier linking this response to a specific poll
        public int PollId { get; set; }

        // Dictionary storing answers with question Id as key and answer as value
        // Reference: GeeksforGeeks, "Dictionary<TKey,TValue> in C#", 2020. Available at: https://www.geeksforgeeks.org/dictionarytkey-tvalue-in-c-sharp/
        public Dictionary<int, string> Answers { get; set; } = new Dictionary<int, string>();

        // Date and time when the response was submitted
        public DateTime SubmittedAt { get; set; }
    }
}

