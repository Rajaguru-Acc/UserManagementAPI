using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        // Get a page of users: skip/take
        IEnumerable<User> GetPaged(int skip, int take);
        int Count();
        User? Get(Guid id);
        User Add(User user);
        bool Update(User user);
        bool Delete(Guid id);
    }
}
