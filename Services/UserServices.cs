using Basic.Models;

namespace Basic.Services
{
    public class UserService
    {
        private readonly Dictionary<Guid, User> _users = new();

        public List<User> GetAll() => _users.Values.ToList();

        public User Get(Guid id) => _users.TryGetValue(id, out var user) ? user : null;

        public void Create(User user) => _users[user.Id] = user;

        public bool Update(Guid id, User updatedUser)
        {
            if (!_users.ContainsKey(id)) return false;
            updatedUser.Id = id;
            _users[id] = updatedUser;
            return true;
        }

        public bool Delete(Guid id) => _users.Remove(id);
    }
}
