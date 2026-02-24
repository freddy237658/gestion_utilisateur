using gestion_utilisateur.models;

namespace gestion_utilisateur.services
{
    public interface IUserService
    {
        public void Create(User user);

        public User? FindById(long id);

        public List<User>? GetAllUser();

        public void UpdateUser(User user);

        public void DeleteUser(long id);
    }
}
