using TrafficAccidents.Domain.Common;

namespace TrafficAccidents.Domain.Accidents;

public sealed class Accident : Entity<AccidentId>
{
  public DateTimeOffset EventDateTime { get; private set; }
  public Department Department { get; private set; } = default!;
  public City City { get; private set; } = default!;
  public AccidentType AccidentType { get; private set; }
  public int VehiclesInvolved { get; private set; }
  public int Victims { get; private set; }
  public string? Description { get; private set; }

  private Accident() { }

  private Accident(
      AccidentId id,
      DateTimeOffset eventDateTime,
      Department department,
      City city,
      AccidentType accidentType,
      int vehiclesInvolved,
      int victims,
      string? description)
  {
    Id = id;
    SetEventDateTime(eventDateTime);
    Department = department;
    City = city;
    AccidentType = accidentType;
    SetVehiclesInvolved(vehiclesInvolved);
    SetVictims(victims);
    SetDescription(description);
  }

  public static Accident Create(
      DateTimeOffset eventDateTime,
      Department department,
      City city,
      AccidentType accidentType,
      int vehiclesInvolved,
      int victims,
      string? description)
  {
    return new Accident(
        AccidentId.New(),
        eventDateTime,
        department,
        city,
        accidentType,
        vehiclesInvolved,
        victims,
        description
    );
  }

  private void SetEventDateTime(DateTimeOffset value)
  {
    if (value == default)
      throw new DomainException("La fecha y hora del evento es obligatoria.");

    EventDateTime = value;
  }

  private void SetVehiclesInvolved(int value)
  {
    if (value <= 0)
      throw new DomainException("El número de vehículos involucrados debe ser mayor a cero.");

    VehiclesInvolved = value;
  }

  private void SetVictims(int value)
  {
    if (value < 0)
      throw new DomainException("El número de víctimas no puede ser negativo.");

    Victims = value;
  }

  private void SetDescription(string? value)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      Description = null;
      return;
    }

    value = value.Trim();

    if (value.Length > 1000)
      throw new DomainException("La descripción no puede exceder 1000 caracteres.");

    Description = value;
  }
}
