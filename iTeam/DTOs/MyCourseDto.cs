using iTeam.Models.Courses;

namespace iTeam.DTOs
{
    public class MyCourseDto
    {
        public string UserId { get; set; }
        public int CourseId { get; set; }
        public bool IsFavorite { get; set; }
        public bool NotifyMe { get; set; }
        public CourseModel Course { get; set; }
    }
}
