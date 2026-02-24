using gestion_utilisateur.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateur.repositories
{
    public class UserRepositoryImplement : IUserRepository
    {
        private readonly List<User> _users;

        public UserRepositoryImplement(List<User> users)
        {
            _users = users;
        }

        public void Save(User user)
        {
            if(user != null)
                _users.Add(user);
        }

        public List<User> GetAllUser()
        {
            return _users;
        }

        public User? GetUserById(long id)
        {
            return _users.Find(u => u.Id == id);
        }

        public void DeleteUser(long id)
        {
            var user = _users.Find(u => u.Id == id);
            if(user == null)
            {
                return;
            }
            else
            {
                _users.Remove(user);
            }
        }

        public void UpdateUser(User user)
        {
            var userModify = _users.Find(u => u.Id == user.Id);
            if( userModify == null )
            {
                return ;
            }
            userModify.Firstname = user.Firstname;
            userModify.Lastname = user.Lastname;
            userModify.Email = user.Email;
        }

    }
}
