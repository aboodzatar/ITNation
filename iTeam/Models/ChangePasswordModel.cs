namespace iTeam.Models
{
    public class ChangePasswordModel
    {
        public string OldPassword { get; set; } // Maps to CurrentPassword in the API
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
