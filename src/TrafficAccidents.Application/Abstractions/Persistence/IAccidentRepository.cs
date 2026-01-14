using TrafficAccidents.Domain.Accidents;

namespace TrafficAccidents.Application.Abstractions.Persistence;

public interface IAccidentRepository
{
  Task AddAsync(Accident accident, CancellationToken ct);
}
