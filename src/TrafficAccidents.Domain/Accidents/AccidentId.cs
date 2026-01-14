using TrafficAccidents.Domain.Common;

namespace TrafficAccidents.Domain.Accidents;

public sealed class AccidentId : ValueObject
{
  public Guid Value { get; }

  private AccidentId(Guid value)
  {
    if (value == Guid.Empty)
      throw new DomainException("AccidentId no puede ser vacío.");

    Value = value;
  }

  public static AccidentId New() => new(Guid.NewGuid());

  public static AccidentId From(Guid value) => new(value);

  protected override IEnumerable<object?> GetEqualityComponents()
  {
    yield return Value;
  }

  public override string ToString() => Value.ToString();
}
