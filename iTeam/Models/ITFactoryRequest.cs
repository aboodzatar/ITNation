namespace iTeam.Models
{
    public class ITFactoryRequest
    {
        public int Id { get; set; }
        public string? UserId { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string RequestType { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Title { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Details { get; set; } = string.Empty;

        public string? WhatsAppLink { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? AdminNotes { get; set; }
        public bool? IsLost { get; set; }
        public string? MaterialLink { get; set; }
    }
}
