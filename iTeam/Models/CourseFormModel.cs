using System.ComponentModel.DataAnnotations;

namespace iTeam.Models
{
    public class CourseFormModel
    {
        public int CourseId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Department { get; set; }

        public string Description { get; set; }
        public string WhatsAppGroupLink { get; set; }
        public string AdvSection { get; set; }
        public DateTime? ReminderDate { get; set; }

        public List<ResourceFormModel> Resources { get; set; } = new List<ResourceFormModel>();
    }

    public class ResourceFormModel
    {
        [Required]
        public string Name { get; set; }

        [Required, Url]
        public string Url { get; set; }

        [Required]
        public string ResourceType { get; set; }
    }
}
