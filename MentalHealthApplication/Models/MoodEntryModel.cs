namespace MentalHealthApplication.Models
{
    public class MoodEntryModel
    {
        public required string Id { get; set; }

        public static DateOnly Date { get; set; }

        public required string Mood { get; set; }

        public required string Journal { get; set; }
    }
}
