using TrafficAccidents.Domain.Common;

namespace TrafficAccidents.Domain.Accidents;

public sealed class City : ValueObject
{
  public string Value { get; }

  private City(string value)
  {
    value = value?.Trim() ?? string.Empty;

    if (string.IsNullOrWhiteSpace(value))
      throw new DomainException("La ciudad es obligatoria.");

    if (value.Length > 80)
      throw new DomainException("La ciudad no puede exceder 80 caracteres.");

    Value = value;
  }

  public static City From(string value) => new(value);

  protected override IEnumerable<object?> GetEqualityComponents()
  {
    yield return Value.ToUpperInvariant();
  }

  public override string ToString() => Value;
}
