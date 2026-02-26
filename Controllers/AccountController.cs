using HW4.Contexts;
using HW4.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace HW4.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Guest()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost] 
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginModel logon)
        {
            if (ModelState.IsValid)
            {
                if (_context.Users.ToList().Count == 0)
                {
                    ModelState.AddModelError("", "Невірний логін або пароль!");
                    return View(logon);
                }

                var users = _context.Users.Where(a => a.Login == logon.Login);
                if (users.ToList().Count == 0)
                {
                    ModelState.AddModelError("", "Невірний логін або пароль!");
                    return View(logon);
                }

                var user = users.First(); 
                string? salt = user.Salt;

                byte[] password = Encoding.Unicode.GetBytes(salt + logon.Password);

                var md5 = MD5.Create();

                byte[] byteHash = md5.ComputeHash(password);

                var hash = new StringBuilder(byteHash.Length); // будівельник для hex-рядка хешу
                for (int i = 0; i < byteHash.Length; i++) // цикл по всіх байтах хешу
                    hash.Append(string.Format("{0:X2}", byteHash[i])); // додаємо двозначне hex-подання

                if (user.PasswordHash != hash.ToString()) // порівняння збереженого хешу з обчисленим
                {
                    ModelState.AddModelError("", "Невірний логін або пароль!"); // повідомлення про помилку
                    return View(logon);
                }

                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("FirstName", user.FirstName);
                HttpContext.Session.SetString("LastName", user.LastName);
                return RedirectToAction("Index", "Home");
            }
            return View(logon);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterModel reg)
        {
            if (ModelState.IsValid)
            {
                var user = new User()
                {
                    FirstName = reg.FirstName,
                    LastName = reg.LastName,
                    Login = reg.Login
                };

                byte[] saltbuf = new byte[16];
                var r = RandomNumberGenerator.Create(); 
                r.GetBytes(saltbuf);

                var sb = new StringBuilder(16); 
                for (int i = 0; i < 16; i++)
                    sb.Append(string.Format("{0:X2}", saltbuf[i]));

                var salt = sb.ToString();

                byte[] password = Encoding.Unicode.GetBytes(salt + reg.Password);

                var md5 = MD5.Create();

                byte[] byteHash = md5.ComputeHash(password);

                var hash = new StringBuilder(byteHash.Length);
                for (int i = 0; i < byteHash.Length; i++)
                    hash.Append(string.Format("{0:X2}", byteHash[i])); 

                user.PasswordHash = hash.ToString();
                user.Salt = salt;
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login"); 
            }
            return View(reg);
        }
    }
}
