using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Entity;
using Microsoft.Extensions.Configuration;
using repository;
namespace Service
{
    public class UserService : IUserService
    {
        private IUserRepository repository;

        private IPasswordService passwordService;
        private IConfiguration configuration;

        public UserService(IUserRepository repository, IPasswordService passwordService,IConfiguration configuration)
        {
            this.repository = repository;
            this.passwordService = passwordService;
            this.configuration = configuration;
        }

        public async Task<User> GetUserById(int id)
        {
            return await repository.GetUserById(id);
        }

        public async Task<User> AddUser(User user)
        {
            return await repository.AddUser(user);
        }

        public bool CheckUserPassword(User user)
        {
            if (this.passwordService.CheckPasswordStrength(user.Password) < configuration.GetValue<int>("PasswordSettings:MinimumStrength"))
                return false;
            return true;
        }

        public async Task<User> Login(User userLogin)
        {
            return await repository.Login(userLogin);
        }

        public async Task<User> UpdateUser(User userToUpdate)
        {
            return await repository.UpdateUser(userToUpdate);
        }
    }
}
