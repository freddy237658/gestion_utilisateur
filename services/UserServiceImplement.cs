using gestion_utilisateur.models;
using gestion_utilisateur.repositories;

namespace gestion_utilisateur.services
{
    public class UserServiceImplement : IUserService
    {

        private readonly UserRepositoryImplement? _repositoryImplement;

        public UserServiceImplement(UserRepositoryImplement repositoryImplement)
        {
            _repositoryImplement = repositoryImplement;
        }

        public void Create(User user)
        {
            _repositoryImplement?.Save(user);
        }

        public User? FindById(long id)
        {
            return _repositoryImplement?.GetUserById(id);
        }

        public List<User>? GetAllUser()
        {
            return _repositoryImplement?.GetAllUser();
        }

        public void UpdateUser(User user)
        {
            _repositoryImplement?.UpdateUser(user);
        }

        public void DeleteUser(long id)
        {
            _repositoryImplement?.DeleteUser(id);
        }
    }
}
