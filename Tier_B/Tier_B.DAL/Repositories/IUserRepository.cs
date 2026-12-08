using Tier_B.DAL.Model;

namespace Tier_B.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetUsers();

        Task CreateUser(User user);

    }
}
