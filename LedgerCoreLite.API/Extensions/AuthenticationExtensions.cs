using LedgerCoreLite.API.Infrastructure;
using LedgerCoreLite.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace LedgerCoreLite.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var secret = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Set Jwt__Key.");

        if (Encoding.UTF8.GetByteCount(secret) < 32)
        {
            throw new InvalidOperationException(
                "JWT key must be at least 32 bytes.");
        }

        var jwt = new JwtSettings(
            secret,
            configuration["Jwt:Issuer"] ?? "LedgerCoreLite",
            configuration["Jwt:Audience"] ?? "LedgerCoreLite.Client"
        );

        services.AddSingleton(jwt);
        services.AddSingleton<TokenService>();

        services
            .AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,

                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwt.Key)),

                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        RequireSignedTokens = true,

                        ValidAlgorithms = new[]
                        {
                            SecurityAlgorithms.HmacSha256
                        },

                        ClockSkew = TimeSpan.FromSeconds(15),

                        NameClaimType = "sub",
                        RoleClaimType = "role"
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = ValidateUserAsync
                };
            });

        services.AddAuthorization();

        return services;
    }

    private static async Task ValidateUserAsync(
        TokenValidatedContext context)
    {
        var subject = context.Principal?
            .FindFirstValue("sub");

        if (!int.TryParse(subject, out var userId)
            || userId <= 0)
        {
            context.Fail("Invalid subject.");
            return;
        }

        var repository = context.HttpContext
            .RequestServices
            .GetRequiredService<IUserRepository>();

        var user = await repository.GetByIdAsync(
            userId,
            context.HttpContext.RequestAborted);

        var tokenRole = context.Principal?
            .FindFirstValue("role");

        if (user is null
            || !user.IsActive
            || user.RoleName != tokenRole)
        {
            context.Fail("Account unavailable.");
        }
    }
}