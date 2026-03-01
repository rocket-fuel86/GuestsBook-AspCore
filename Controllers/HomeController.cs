using HW4.Contexts;
using HW4.Models;
using HW4.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HW4.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMessageRepository _repository;

        public HomeController(IMessageRepository repository) => _repository = repository;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.IsAuth = HttpContext.Session.GetInt32("UserId") != null;
            return View(await _repository.GetAllMessages());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMessage(string text)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(text))
                return RedirectToAction("Index");

            var message = new Message
            {
                UserId = userId.Value,
                Text = text,
                DateTime = DateTime.Now
            };

            await _repository.CreateMessage(message);
            await _repository.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
