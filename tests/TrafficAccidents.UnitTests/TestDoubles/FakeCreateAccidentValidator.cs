using FluentValidation;
using FluentValidation.Results;
using TrafficAccidents.Application.Accidents.Commands.CreateAccident;

namespace TrafficAccidents.UnitTests.TestDoubles;

public sealed class FakeCreateAccidentValidator : IValidator<CreateAccidentCommand>
{
  // Un validador real pero vacío, solo para entregar el descriptor sin inventarlo.
  private static readonly InlineValidator<CreateAccidentCommand> _empty =
      new InlineValidator<CreateAccidentCommand>();

  // --- Métodos genéricos ---
  public ValidationResult Validate(CreateAccidentCommand instance)
      => new ValidationResult();

  public Task<ValidationResult> ValidateAsync(
      CreateAccidentCommand instance,
      CancellationToken cancellationToken = default)
      => Task.FromResult(new ValidationResult());

  // --- Métodos NO genéricos requeridos por FluentValidation ---
  public ValidationResult Validate(IValidationContext context)
      => new ValidationResult();

  public Task<ValidationResult> ValidateAsync(
      IValidationContext context,
      CancellationToken cancellationToken = default)
      => Task.FromResult(new ValidationResult());

  public bool CanValidateInstancesOfType(Type type)
      => type == typeof(CreateAccidentCommand);

  public IValidatorDescriptor CreateDescriptor()
      => _empty.CreateDescriptor();
}
