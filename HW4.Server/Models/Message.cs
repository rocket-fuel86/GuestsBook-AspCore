using System.ComponentModel.DataAnnotations;

namespace HW4.Server.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Text { get; set; }
        public DateTime DateTime { get; set; }
        public User? User { get; set; }
    }
}
