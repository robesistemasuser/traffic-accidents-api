using TrafficAccidents.Application.Abstractions.Persistence;
using TrafficAccidents.Domain.Accidents;

public class FakeAccidentRepository : IAccidentRepository
{
  public List<Accident> StoredAccidents { get; } = new();

  public Task AddAsync(Accident accident, CancellationToken ct)
  {
    StoredAccidents.Add(accident);
    return Task.CompletedTask;
  }
}
