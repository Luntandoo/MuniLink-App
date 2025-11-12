namespace MuniLink.Models
{
    public class Poll
    {
        public int Id { get; set; }

        // Title and description for the poll page
        public string? Title { get; set; }
        public string? Description { get; set; }

        // List of questions in the poll
        public List<string> Questions { get; set; } = new List<string>();

        // Options for each question (question index -> list of options)
        public Dictionary<int, List<string>> Options { get; set; } = new Dictionary<int, List<string>>();

   
        // Votes per option per question (question index -> dictionary<option, count>)
        // Reference: Stack Overflow, "How to count votes using Dictionary in C#", 2021. Available at: https://stackoverflow.com/questions/67202179/how-to-count-votes-using-dictionary-in-c-sharp
        public Dictionary<int, Dictionary<string, int>> Votes { get; set; } = new Dictionary<int, Dictionary<string, int>>();




    }
}
