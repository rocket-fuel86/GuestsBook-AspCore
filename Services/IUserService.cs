using HW4.Models;

namespace HW4.Services
{
    public interface IUserService
    {
        User? Authenticate(string login, string password);
        void Register(RegisterModel model);
    }
}
