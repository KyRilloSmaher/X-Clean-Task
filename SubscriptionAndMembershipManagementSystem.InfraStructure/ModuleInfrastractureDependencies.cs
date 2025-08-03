using Microsoft.Extensions.DependencyInjection;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using SubscriptionAndMembershipManagementSystem.InfraStructure.Repositories;

namespace SubscriptionAndMembershipManagementSystem.InfraStructure
{
    public static class ModuleInfrastractureDependencies
    {
        public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services)
        {
            services.AddTransient<IPlanRepository,PlanRepository>();
            services.AddTransient<IPaymentRepository,PaymentRepository>();
            services.AddTransient<IUserRepository,UserRepository>();
            services.AddTransient<ISubscriptionRepository,SubscriptionRepository>();
            services.AddTransient<IRefreshTokenRepository,ResfreshTokenRepository>();

            return services;
        }
    }
}
