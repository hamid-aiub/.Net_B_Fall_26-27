using Tier_B.DAL.Model;
using Tier_B.DAL.Repositories;

namespace Tier_B.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task CreateUser(User user)
        {
            await _repo.CreateUser(user);
        }

    }
}
