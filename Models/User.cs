using System.ComponentModel.DataAnnotations;

namespace HW4.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Login { get; set; }
        public string? PasswordHash { get; set; }
        public string? Salt { get; set; }
        public List<Message>? Messages { get; set; }
    }
}
