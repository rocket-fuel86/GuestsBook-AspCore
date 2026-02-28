using HW4.Models;

namespace HW4.Services
{
    public interface IMessageService
    {
        List<Message> GetMessages();
        void AddMessage(int userId, string text);
    }
}
