
using Glossary.Application.Abstractions.Persistence;
using Glossary.Infrastructure.Persistence;
using Glossary.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Glossary.Application.Abstractions.Security;
using Glossary.Infrastructure.Security;

namespace Glossary.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<GlossaryDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("GlossaryDatabase")));

        services.AddScoped<IGlossaryTermRepository, GlossaryTermRepository>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();

        services.AddScoped<IPasswordHasher, PasswordHasherService>();

        return services;
    }
}
