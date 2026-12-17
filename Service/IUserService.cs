using Entity;

namespace Service
{
    public interface IUserService
    {
        Task<User> AddUser(User user);
        bool CheckUserPassword(User user);
        Task<User> GetUserById(int id);
        Task<User> Login(User userLogin);
        Task<User> UpdateUser(User userToUpdate);
    }
}