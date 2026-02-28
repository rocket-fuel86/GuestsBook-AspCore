using HW4.Contexts;
using HW4.Models;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace HW4.Services
{
    public class MessageService : IMessageService
    {
        private readonly AppDbContext _context;

        public MessageService(AppDbContext context)
        {
            _context = context;
        }

        public void AddMessage(int userId, string text)
        {
            _context.Messages.Add(new Message
            {
                UserId = userId,
                Text = text,
                DateTime = DateTime.Now
            });

            _context.SaveChanges();
        }

        public List<Message> GetMessages()
        {
            return _context.Messages
                .Include(m => m.User)
                .OrderByDescending(m => m.DateTime)
                .ToList();
        }
    }
}
