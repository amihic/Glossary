
using Glossary.Application.Abstractions.Persistence;
using Glossary.Infrastructure.Persistence;
using Glossary.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Glossary.Application.Abstractions.Security;
using Glossary.Infrastructure.Security;
using Glossary.Infrastructure.Persistence.Seeding;

namespace Glossary.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GlossaryDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("GlossaryDatabase")));

        services.AddScoped<IGlossaryTermRepository, GlossaryTermRepository>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();

        services.AddScoped<IPasswordHasher, PasswordHasherService>();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        var jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>();

        if (jwtSettings is null ||
            string.IsNullOrWhiteSpace(jwtSettings.SecretKey) ||
            System.Text.Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < 32 ||
            string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
            string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
            jwtSettings.ExpirationMinutes <= 0)
        {
            throw new InvalidOperationException("JWT configuration is missing or invalid.");
        }


        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<GlossaryDbSeeder>();

        return services;
    }
}
