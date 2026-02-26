using HW4.Contexts;
using HW4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HW4.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var messages = _context.Messages
                .Include(m => m.User)
                .OrderByDescending(m => m.DateTime)
                .ToList();

            ViewBag.IsAuth = HttpContext.Session.GetInt32("UserId") != null;
            return View(messages);
        }

        [HttpPost]
        public IActionResult AddMessage(string text)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            _context.Messages.Add(new Message
            {
                UserId = userId.Value,
                Text = text,
                DateTime = DateTime.Now
            });

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
