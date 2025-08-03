using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SubscriptionAndMembershipManagementSystem.InfraStructure.Context;
using SubscriptionAndMembershipManagementSystem.InfraStructure;
using SubscriptionAndMembershipManagementSystem.MiddleWares;
using SubscriptionAndMembershipManagementSystem.Application;
using SubscriptionAndMembershipManagementSystem.Application.DTOs.Plans;
using SubscriptionAndMembershipManagementSystem.Helpers;
using SubscriptionAndMembershipManagementSystem.Application.Helpers;
using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using SubscriptionAndMembershipManagementSystem.Domain.Models;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//Swagger Gn
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Application_API ", Version = "v1" });
    c.EnableAnnotations();

    c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme (Example: 'Bearer 12345abcdef')",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = JwtBearerDefaults.AuthenticationScheme

    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                 {
                 new OpenApiSecurityScheme
                 {
                     Reference = new OpenApiReference
                     {
                         Type = ReferenceType.SecurityScheme,
                         Id = JwtBearerDefaults.AuthenticationScheme
                     }
                 },
                 Array.Empty<string>()
                 }
               });
});


#region Connection To SQL SERVER
var connectionString = builder.Configuration.GetConnectionString("Local");
builder.Services.AddDbContext<ApplicationDBContext>(opt => { opt.UseSqlServer(connectionString); });
builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDBContext>()
    .AddDefaultTokenProviders();
#endregion
#region Dependency injections
builder.Services.AddInfrastructureDependencies()
                 .AddApplicationDependencies(builder.Configuration);
//                 .AddServiceRegisteration(builder.Configuration);

builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddSingleton<IUrlHelperFactory, UrlHelperFactory>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUrlHelper>(x =>
    x.GetRequiredService<IUrlHelperFactory>().GetUrlHelper(x.GetRequiredService<IActionContextAccessor>().ActionContext));


#endregion
#region Serilog
//Log.Logger = new LoggerConfiguration()
//              .ReadFrom.Configuration(builder.Configuration).CreateLogger();
//builder.Services.AddSerilog();
builder.Services.AddLogging();
#endregion
#region AllowCORS
var CORS = "_DefaultCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CORS,
                      policy =>
                      {
                          policy.AllowAnyHeader();
                          policy.AllowAnyMethod();
                          policy.AllowAnyOrigin();
                      });
});

#endregion
#region  Register-FluentValidation
builder.Services
    .AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters()
    .AddValidatorsFromAssemblyContaining(typeof(CreatePlanDTO));
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToList()
            );

        var apiResponse = GeneralResponse.FinalResponse(
         new Response<bool>
         {
             StatusCode = System.Net.HttpStatusCode.BadRequest,
             ErrorsBag = errors,
             Data = false,
             Message = "Validation Errors !"
         }
        );

        return apiResponse;
    };
});
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
}
app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
