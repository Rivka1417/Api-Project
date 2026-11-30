using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Entity;
using repository;
namespace Service
{
    public class UserService : IUserService
    {
        private IUserRepository repository;

        private IPasswordService passwordService;

        public UserService(IUserRepository repository, IPasswordService passwordService)
        {
            this.repository = repository;
            this.passwordService = passwordService;
        }

        public async Task<User> GetUserById(int id)
        {
            return await repository.GetUserById(id);
        }

        public User AddUser(User user)
        {
            //Is 2 the right limit? The assignment asks a weak password (score below 3) to return 400
            if (this.passwordService.CheckPasswordStrength(user.Password) < 2)
                throw new ValidationException("The password is too weak");
            return repository.AddUser(user);
        }

        public async Task<User> Login(UserLogin userLogin)
        {
            return await repository.Login(userLogin);
        }

        //Where is the password checked on update? The assignment asks PUT with a weak password (score below 3) to return 400
        public async Task<User> UpdateUser(int id, User userToUpdate)
        {
            return await repository.UpdateUser(id, userToUpdate);
        }
    }
}
