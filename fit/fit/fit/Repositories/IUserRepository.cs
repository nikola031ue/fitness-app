using System;
using fit.Models;

namespace fit.Repositories
{
    public interface IUserRepository
    {
        User GetById(Guid id);
        User GetByEmail(string email);
        bool EmailExists(string email);
        User Create(User user);
        void Update(User user);
        void UpdateProfile(Guid id, string firstName, string lastName);
    }
}
