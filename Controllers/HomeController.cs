using HW4.Contexts;
using HW4.Models;
using HW4.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HW4.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMessageService _messageService;

        public HomeController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.IsAuth = HttpContext.Session.GetInt32("UserId") != null;
            return View(_messageService.GetMessages());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddMessage(string text)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(text))
            {
                _messageService.AddMessage(userId.Value, text);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
