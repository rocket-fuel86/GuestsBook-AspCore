using HW4.Server.Contexts;
using HW4.Server.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace HW4.Server.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context) => _context = context;

        public async Task<List<User>> GetAllUsers() => await _context.Users.ToListAsync();

        public IQueryable<User> GetUsersByLogin(LoginModel user) => _context.Users.Where(x => x.Login == user.Login);

        public async Task<User> CreateAndHashPassword(User user, RegisterModel model) =>
            await Task.Run(() =>
            {
                var saltbuf = new byte[16];

                var randomNumberGenerator = RandomNumberGenerator.Create();
                randomNumberGenerator.GetBytes(saltbuf);

                StringBuilder sb = new(16);
                for (int i = 0; i < 16; i++)
                    sb.Append(string.Format("{0:X2}", saltbuf[i]));

                string salt = sb.ToString();
                byte[] password = Encoding.Unicode.GetBytes(salt + model.Password);
                byte[] hashPassword = SHA256.HashData(password);

                StringBuilder hash = new(hashPassword.Length);
                for (int i = 0; i < hashPassword.Length; i++)
                    hash.Append(string.Format("{0:X2}", hashPassword[i]));

                user.PasswordHash = hash.ToString();
                user.Salt = salt;

                return user;
            });

        public async Task<bool> IsPasswordCorrect(User user, LoginModel model) =>
            await Task.Run(() =>
            {
                string salt = user.Salt;
                byte[] password = Encoding.Unicode.GetBytes(salt + model.Password);
                byte[] hashPassword = SHA256.HashData(password);

                StringBuilder hash = new(hashPassword.Length);
                for (int i = 0; i < hashPassword.Length; i++)
                    hash.Append(string.Format("{0:X2}", hashPassword[i]));

                return user.PasswordHash != hash.ToString();
            });

        public async Task<bool> IsLoginExists(string? login) =>
            await _context.Users.AnyAsync(x => x.Login == login);


        public async Task AddUserToDb(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
    }
}
