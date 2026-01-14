using TrafficAccidents.Domain.Common;

namespace TrafficAccidents.Domain.Accidents;

public sealed class Department : ValueObject
{
  public string Value { get; }

  private Department(string value)
  {
    value = value?.Trim() ?? string.Empty;

    if (string.IsNullOrWhiteSpace(value))
      throw new DomainException("El departamento es obligatorio.");

    if (value.Length > 80)
      throw new DomainException("El departamento no puede exceder 80 caracteres.");

    Value = value;
  }

  public static Department From(string value) => new(value);

  protected override IEnumerable<object?> GetEqualityComponents()
  {
    yield return Value.ToUpperInvariant();
  }

  public override string ToString() => Value;
}
