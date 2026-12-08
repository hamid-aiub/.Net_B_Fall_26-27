using Microsoft.Extensions.DependencyInjection;
using Tier_B.BLL.Services;
using Tier_B.DAL;

namespace Tier_B.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
