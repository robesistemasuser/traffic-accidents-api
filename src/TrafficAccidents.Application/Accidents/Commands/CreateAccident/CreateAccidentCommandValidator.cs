using FluentValidation;

namespace TrafficAccidents.Application.Accidents.Commands.CreateAccident;

public sealed class CreateAccidentCommandValidator : AbstractValidator<CreateAccidentCommand>
{
  public CreateAccidentCommandValidator()
  {
    RuleFor(x => x.EventDateTime).NotEmpty();
    RuleFor(x => x.Department).NotEmpty().MaximumLength(80);
    RuleFor(x => x.City).NotEmpty().MaximumLength(80);
    RuleFor(x => x.AccidentType).InclusiveBetween(0, 99);
    RuleFor(x => x.VehiclesInvolved).GreaterThanOrEqualTo(0);
    RuleFor(x => x.Victims).GreaterThanOrEqualTo(0);
    RuleFor(x => x.Description).MaximumLength(1000);
  }
}
