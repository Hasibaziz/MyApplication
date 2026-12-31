using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;
using MyApplication.Infrastructure.Identity;

namespace MyApplication.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var server = configuration["Database:Server"]
            ?? throw new InvalidOperationException("Database:Server is not configured.");
        var database = configuration["Database:Database"]
            ?? throw new InvalidOperationException("Database:Database is not configured.");
        var username = configuration["Database:Username"]
            ?? throw new InvalidOperationException("Database:Username is not configured.");
        var password = configuration["MYAPPLICATION_DB_PASSWORD"]
            ?? throw new InvalidOperationException("MYAPPLICATION_DB_PASSWORD is not configured.");

        var connectionStringBuilder = new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            UserID = username,
            Password = password,
            Encrypt = true,
            TrustServerCertificate = true
        };

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionStringBuilder.ConnectionString));

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequiredLength = 12;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredUniqueChars = 4;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }
}
