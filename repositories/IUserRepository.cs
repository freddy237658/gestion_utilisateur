using gestion_utilisateur.models;

namespace gestion_utilisateur.repositories
{
    public interface IUserRepository
    {
        public void Save(User user);

        public List<User> GetAllUser();

        public User? GetUserById(long id);

        public void DeleteUser(long id);

        public void UpdateUser(User user);
    }
}
