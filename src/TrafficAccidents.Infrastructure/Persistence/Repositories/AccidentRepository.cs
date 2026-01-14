using TrafficAccidents.Application.Abstractions.Persistence;
using TrafficAccidents.Domain.Accidents;
using TrafficAccidents.Infrastructure.Persistence.Entities;

namespace TrafficAccidents.Infrastructure.Persistence.Repositories;

public sealed class AccidentRepository : IAccidentRepository
{
  private readonly AppDbContext _db;

  public AccidentRepository(AppDbContext db)
  {
    _db = db;
  }

  public async Task AddAsync(Accident accident, CancellationToken ct)
  {
    var entity = new AccidentEntity
    {
      Id = accident.Id.Value,
      EventDateTime = accident.EventDateTime,
      Department = accident.Department.Value,
      City = accident.City.Value,
      AccidentType = (int)accident.AccidentType,
      VehiclesInvolved = accident.VehiclesInvolved,
      Victims = accident.Victims,
      Description = accident.Description
    };

    _db.Accidents.Add(entity);
    await _db.SaveChangesAsync(ct);
  }
}
