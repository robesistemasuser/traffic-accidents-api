namespace TrafficAccidents.Infrastructure.Persistence.Entities;

public sealed class AccidentEntity
{
  public Guid Id { get; set; }

  public DateTimeOffset EventDateTime { get; set; }

  public string Department { get; set; } = default!;
  public string City { get; set; } = default!;

  public int AccidentType { get; set; }

  public int VehiclesInvolved { get; set; }
  public int Victims { get; set; }

  public string? Description { get; set; }
}
