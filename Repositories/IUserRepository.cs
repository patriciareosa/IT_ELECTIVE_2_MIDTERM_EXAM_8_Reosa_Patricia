using ConferenceCheckInSystem.Models;

namespace ConferenceCheckInSystem.Repositories
{
    public interface IUserRepository
    {
        User? GetUserByUsername(string username);
        void AddUser(User user);
    }
}