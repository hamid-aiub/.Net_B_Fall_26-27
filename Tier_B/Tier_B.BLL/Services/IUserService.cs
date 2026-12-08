using System;
using System.Collections.Generic;
using System.Text;
using Tier_B.DAL.Model;

namespace Tier_B.BLL.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetUsers();
        Task CreateUser(User user);
    }
}
