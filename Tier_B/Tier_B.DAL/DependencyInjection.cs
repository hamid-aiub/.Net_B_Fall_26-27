using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tier_B.DAL.EF;
using Tier_B.DAL.Repositories;

namespace Tier_B.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}
