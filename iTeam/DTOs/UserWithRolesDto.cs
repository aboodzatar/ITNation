namespace iTeam.DTOs
{
    public class UserWithRolesDto
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string? PhoneNumber { get; set; } //  Add this

        public List<string> Roles { get; set; }
    }
}
