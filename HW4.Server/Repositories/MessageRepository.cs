using HW4.Server.Contexts;
using HW4.Server.Models;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace HW4.Server.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly AppDbContext _context;

        public MessageRepository(AppDbContext context) => _context = context;

        public async Task<List<Message>> GetAllMessages()
        {
            var myDbContext = _context.Messages.Include(x => x.User);
            return await myDbContext.ToListAsync();
        }

        public async Task<List<Message>> GetSelfMessages(User concreteUser)
        {
            var myDbContext = _context.Messages.Where(m => m.User.Id == concreteUser.Id);
            return await myDbContext.ToListAsync();
        }

        public async Task<Message?> GetMessageDetails(int? id) =>
            await _context.Messages
                  .Include(m => m.User)
                  .FirstOrDefaultAsync(m => m.Id == id);

        public IQueryable<User> GetUserByLogin(string? login) => _context.Users.Where(x => x.Login == login);

        public async Task<Message?> GetMessage(int? id) => await _context.Messages.FindAsync(id);

        public async Task SaveChanges() => await _context.SaveChangesAsync();

        public void UpdateMessage(Message msg) => _context.Update(msg);

        public async Task CreateMessage(Message msg) => await _context.AddAsync(msg);

        public async Task DeleteMessage(int id)
        {
            var message = await GetMessage(id);

            if (message != null)
                _context.Messages.Remove(message);
        }

        public async Task<bool> MessageExists(int id) => await _context.Messages.AnyAsync(e => e.Id == id);
    }
}
