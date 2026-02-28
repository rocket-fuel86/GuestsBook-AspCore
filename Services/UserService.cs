using HW4.Contexts;
using HW4.Models;
using System.Security.Cryptography;
using System.Text;

namespace HW4.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public User? Authenticate(string login, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Login == login);
            if (user == null) return null;

            string? salt = user.Salt;

            byte[] passwordBytes = Encoding.Unicode.GetBytes(salt + password);

            var md5 = MD5.Create();

            byte[] byteHash = md5.ComputeHash(passwordBytes);

            var hash = new StringBuilder(byteHash.Length);
            for (int i = 0; i < byteHash.Length; i++)
                hash.Append(string.Format("{0:X2}", byteHash[i]));

            return hash.ToString() == user.PasswordHash ? user : null;
        }

        public void Register(RegisterModel model)
        {
            byte[] saltbuf = new byte[16];
            var r = RandomNumberGenerator.Create();
            r.GetBytes(saltbuf);

            var sb = new StringBuilder(16);
            for (int i = 0; i < 16; i++)
                sb.Append(string.Format("{0:X2}", saltbuf[i]));

            var salt = sb.ToString();

            byte[] password = Encoding.Unicode.GetBytes(salt + model.Password);

            var md5 = MD5.Create();

            byte[] byteHash = md5.ComputeHash(password);

            var hash = new StringBuilder(byteHash.Length);
            for (int i = 0; i < byteHash.Length; i++)
                hash.Append(string.Format("{0:X2}", byteHash[i]));

            var user = new User
            {
                Login = model.Login,
                Salt = salt,
                PasswordHash = hash.ToString()
            };

            _context.Users.Add(user);
            _context.SaveChanges();
        }
    }
}
