using HW4.Server.Contexts;
using HW4.Server.Models;
using HW4.Server.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace HW4.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public AccountController(IUserRepository repository) => _repository = repository;

        [HttpGet("me")]
        public IActionResult Me()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            return Ok(new { isAuth = userId != null });
        }

        [HttpPost("guest")]
        public IActionResult Guest()
        {
            HttpContext.Session.Clear();
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if ((await _repository.GetAllUsers()).Count == 0)
                return BadRequest(new { error = "No users registered yet" });

            var users = _repository.GetUsersByLogin(model);
            if (!users.Any())
                return Unauthorized(new { error = "Incorrect login or password" });

            var user = users.First();
            if (await _repository.IsPasswordCorrect(user, model))
                return Unauthorized(new { error = "Incorrect login or password" });

            HttpContext.Session.SetInt32("UserId", user.Id);
            return Ok(new { login = user.Login });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _repository.IsLoginExists(model.Login))
                return BadRequest(new { error = "This login is taken!" });

            User user = new()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Login = model.Login
            };

            user = await _repository.CreateAndHashPassword(user, model);
            await _repository.AddUserToDb(user);

            HttpContext.Session.SetInt32("UserId", user.Id);
            return Ok(new { login = user.Login });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok();
        }
    }
}
