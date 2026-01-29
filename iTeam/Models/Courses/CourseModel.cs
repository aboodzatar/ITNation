namespace iTeam.Models.Courses
{
    public class CourseModel
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public string Description { get; set; }
        public List<CourseResource> Resources { get; set; } = new List<CourseResource>();
        public string? WhatsAppGroupLink { get; set; }
        public string? AdvSection { get; set; }
        public DateTime? ReminderDate { get; set; }
        public bool IsFavorite { get; set; }

    }
}
