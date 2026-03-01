using System.ComponentModel.DataAnnotations;

namespace HW4.Server.Models
{
    public class RegisterModel
    {
        [Required]
        public string? FirstName { get; set; }

        [Required]
        public string? LastName { get; set; }

        [Required]
        public string? Login { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Passwords dont match")]
        [DataType(DataType.Password)]
        public string? PasswordConfirm { get; set; }
    }
}
