using Entity;

namespace repository
{
    public interface IUserRepository
    {
        User AddUser(User user);
        Task<User> GetUserById(int id);
        Task<User> Login(User userLogin);
        Task<User> UpdateUser(User userToUpdate);
    }
}