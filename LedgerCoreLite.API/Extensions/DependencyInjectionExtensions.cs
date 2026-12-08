using LedgerCoreLite.BLL.Services;
using LedgerCoreLite.DAL.Infrastructure;
using LedgerCoreLite.DAL.Interfaces;
using LedgerCoreLite.DAL.Repositories;

namespace LedgerCoreLite.API.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connection = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Set ConnectionStrings__DefaultConnection.");

        // Database
        services.AddSingleton(new LedgerDb(connection));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();

        // Password Hashing
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        // Business Services
        services.AddScoped<AuthService>();
        services.AddScoped<AccountService>();
        services.AddScoped<TransactionService>();
        services.AddScoped<AuditService>();

        return services;
    }
}