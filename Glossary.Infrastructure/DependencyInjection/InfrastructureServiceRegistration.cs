
using Glossary.Application.Abstractions.Persistence;
using Glossary.Infrastructure.Persistence;
using Glossary.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

        return services;
    }
}
