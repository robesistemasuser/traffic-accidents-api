using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using TrafficAccidents.Application.Abstractions.Clock;
using TrafficAccidents.Application.Abstractions.Persistence;

using TrafficAccidents.Infrastructure.Persistence;
using TrafficAccidents.Infrastructure.Persistence.Read;
using TrafficAccidents.Infrastructure.Persistence.Repositories;
using TrafficAccidents.Infrastructure.Services;

namespace TrafficAccidents.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(
      this IServiceCollection services,
      IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    services.AddScoped<IAccidentRepository, AccidentRepository>();
    services.AddScoped<IAccidentReadService, AccidentReadService>();
    services.AddSingleton<IClock, SystemClock>();

    return services;
  }
}
