using Entity;

namespace Service
{
    public interface IUserService
    {
        //The assignment asks all functions to use async/await: return Task<User> here
        User AddUser(User user);
        Task<User> GetUserById(int id);
        Task<User> Login(UserLogin userLogin);
        Task<User> UpdateUser(int id, User userToUpdate);
    }
}