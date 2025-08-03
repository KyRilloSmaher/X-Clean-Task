using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using SubscriptionAndMembershipManagementSystem.Domain.SettingsModels;
using System.Text;
using SubscriptionAndMembershipManagementSystem.Application.Mappings;
using SubscriptionAndMembershipManagementSystem.Domain.RepositoriesInterfaces;
using SubscriptionAndMembershipManagementSystem.InfraStructure.Repositories;
using SubscriptionAndMembershipManagementSystem.Application.IServices;
using SubscriptionAndMembershipManagementSystem.Application.Services;

namespace SubscriptionAndMembershipManagementSystem.Application
{
    public static class ModuleApplicationDependencies
    {
        public static IServiceCollection AddApplicationDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            // Register Application Services 


            services.AddTransient<IPlanService, PlanService>();
            services.AddTransient<IPaymentService, PaymentService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ISubscriptionService, SubscriptionService>();
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<IPaymentService, PaymentService>();
            services.AddTransient<IPaymentProcessService, PaymentProcessService>();
            services.AddTransient<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<ResponseHandler>();




            // Register Automapper

            services.AddAutoMapper(typeof(ModuleApplicationDependencies).Assembly);



            // Email
            var emailSettings = new EmailSettings();
            configuration.GetSection(nameof(emailSettings)).Bind(emailSettings);
            services.AddSingleton(emailSettings);

            //JWT Authentication
            var jwtSettings = new JwtSettings();
            configuration.GetSection(nameof(jwtSettings)).Bind(jwtSettings);
            services.AddSingleton(jwtSettings);


            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
           .AddJwtBearer(x =>
           {
               x.RequireHttpsMetadata = false;
               x.SaveToken = true;
               x.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuer = jwtSettings.ValidateIssuer,
                   ValidIssuers = new[] { jwtSettings.Issuer },
                   ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
                   IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings.Secret)),
                   ValidAudience = jwtSettings.Audience,
                   ValidateAudience = jwtSettings.ValidateAudience,
                   ValidateLifetime = jwtSettings.ValidateLifeTime,
               };
           });
            return services;
        }

    }
}
