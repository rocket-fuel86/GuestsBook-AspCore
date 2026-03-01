using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HW4.Server.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Login { get; set; }
        public string? PasswordHash { get; set; }
        public string? Salt { get; set; }
        [JsonIgnore]
        public List<Message>? Messages { get; set; }
    }
}
