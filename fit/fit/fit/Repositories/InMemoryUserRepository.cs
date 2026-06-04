using System;
using System.Collections.Concurrent;
using fit.Models;

namespace fit.Repositories
{
    /// <summary>
    /// Thread-safe in-memory user store.
    /// Replace with an EF/SQL implementation by implementing IUserRepository.
    /// </summary>
    public class InMemoryUserRepository : IUserRepository
    {
        private static readonly ConcurrentDictionary<Guid, User> _store =
            new ConcurrentDictionary<Guid, User>();

        public User GetById(Guid id)
        {
            _store.TryGetValue(id, out var user);
            return user;
        }

        public User GetByEmail(string email)
        {
            foreach (var u in _store.Values)
            {
                if (string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase))
                    return u;
            }
            return null;
        }

        public bool EmailExists(string email)
        {
            return GetByEmail(email) != null;
        }

        public User Create(User user)
        {
            user.Id = Guid.NewGuid();
            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true;
            _store[user.Id] = user;
            return user;
        }

        public void Update(User user)
        {
            _store[user.Id] = user;
        }

        public void UpdateProfile(Guid id, string firstName, string lastName)
        {
            if (_store.TryGetValue(id, out var user))
            {
                user.FirstName = firstName;
                user.LastName = lastName;
            }
        }
    }
}
