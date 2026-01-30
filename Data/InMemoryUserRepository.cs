using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    // Thread-safe in-memory repository using ConcurrentDictionary
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<Guid, User> _users = new();

        public InMemoryUserRepository()
        {
            var seed = new User { Id = Guid.NewGuid(), Name = "Admin", Email = "admin@example.com", CreatedAt = DateTime.UtcNow };
            _users[seed.Id] = seed;
        }

        public User Add(User user)
        {
            // enforce unique email
            if (_users.Values.Any(u => string.Equals(u.Email, user.Email, StringComparison.OrdinalIgnoreCase)))
                throw new DuplicateEmailException(user.Email);

            var id = Guid.NewGuid();
            user.Id = id;
            user.CreatedAt = DateTime.UtcNow;
            _users[id] = user;
            return user;
        }

        public bool Delete(Guid id)
        {
            return _users.TryRemove(id, out _);
        }

        public User? Get(Guid id)
        {
            return _users.TryGetValue(id, out var user) ? user : null;
        }

        public IEnumerable<User> GetAll() => _users.Values;

        public IEnumerable<User> GetPaged(int skip, int take)
        {
            if (skip < 0) skip = 0;
            if (take <= 0) take = 50;
            // materialize into array once to avoid multiple enumeration and thread issues
            var arr = _users.Values.ToArray();
            return arr.Skip(skip).Take(take);
        }

        public int Count() => _users.Count;

        public bool Update(User user)
        {
            if (!_users.TryGetValue(user.Id, out var existing)) return false;
            // Preserve CreatedAt from existing record
            user.CreatedAt = existing.CreatedAt;
            _users[user.Id] = user;
            return true;
        }
    }
}
