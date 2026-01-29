using System.ComponentModel.DataAnnotations;

namespace iTeam.Models.Auth
{
    public class RegisterModel
    {
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

    }
}

