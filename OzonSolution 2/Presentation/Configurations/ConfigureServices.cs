using Ozon.Interface.Repositories;
using Ozon.Repositories;

namespace Ozon.Services
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}
