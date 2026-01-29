namespace iTeam.DTOs
{
    public class UpdateStatusDto
    {
        public string Status { get; set; } = "Pending";
        public string? AdminNotes { get; set; }
    }
}
