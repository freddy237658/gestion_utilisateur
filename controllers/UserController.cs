using gestion_utilisateur.models;
using gestion_utilisateur.services;

namespace gestion_utilisateur.controllers
{
    public class UserController
    {
        private readonly UserServiceImplement _userService;

        public UserController(UserServiceImplement userService)
        {
            _userService = userService;
        }

        public User CreateUser(long id, string firstName, string lastName, string email)
        {
            User user = new User(id, firstName, lastName, email);
            _userService?.Create(user);
            return user;
        }

        public void GetAllUser()
        {
            List<User>? users = _userService.GetAllUser();
            if (users == null) return;
            foreach(var user in users)
            {
                user.ToString();
            }
        }

        public User? getUserById(long id)
        {
            return _userService?.FindById(id);
        }

        public void UpdateUser(User user)
        {
            _userService.UpdateUser(user);
        }

        public void DeleteUser(long id)
        {
            _userService.DeleteUser(id);
        }

    }
}
