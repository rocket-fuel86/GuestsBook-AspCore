using HW4.Server.Contexts;
using HW4.Server.Models;
using HW4.Server.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HW4.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageRepository _repository;

        public MessagesController(IMessageRepository repository) => _repository = repository;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var messages = await _repository.GetAllMessages();
            return Ok(messages.Select(m => new
            {
                m.Id,
                m.Text,
                m.DateTime,
                UserLogin = m.User?.Login
            }));
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] string text)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Unauthorized();
            if (string.IsNullOrWhiteSpace(text)) return BadRequest();

            var message = new Message
            {
                UserId = userId.Value,
                Text = text,
                DateTime = DateTime.Now
            };

            await _repository.CreateMessage(message);
            await _repository.SaveChanges();
            return Ok();
        }
    }
}
