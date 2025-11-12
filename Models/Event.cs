namespace MuniLink.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Date portion (day of event). Time is separate (TimeSpan).
        public DateTime Date { get; set; }

        // Time of the event (start time). Use TimeSpan for clear separation of date + time.
        public TimeSpan Time { get; set; }

        // Cost in ZAR. Use decimal for currency.
        public decimal Cost { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int Priority { get; set; } // 1=High, 2=Medium, 3=Low

    }
}
