using HW4.Contexts;
using HW4.Models;
using HW4.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace HW4.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _repository;

        public AccountController(IUserRepository repository) => _repository = repository;

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if ((await _repository.GetAllUsers()).Count == 0)
                return RedirectToAction("Register", "Account");

            return View(nameof(Login));
        }

        [HttpPost] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if ((await _repository.GetAllUsers()).Count == 0)
                return RedirectToAction("Register", "Account");
            if (!ModelState.IsValid)
                return View(model);

            var users = _repository.GetUsersByLogin(model);

            if (!users.Any())
            {
                ModelState.AddModelError("", "Incorect password or login");
                return View(model);
            }

            var user = users.First();

            if (await _repository.IsPasswordCorrect(user, model))
            {
                ModelState.AddModelError("", "Incorrect login or password!");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _repository.IsLoginExists(model.Login))
            {
                ModelState.AddModelError("", "This login is taken!");
                return View(model);
            }

            User user = new()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Login = model.Login
            };
            user = await _repository.CreateAndHashPassword(user, model);

            await _repository.AddUserToDb(user);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Guest()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
