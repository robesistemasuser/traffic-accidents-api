using FluentValidation;
using MediatR;
using TrafficAccidents.Application.Abstractions.Clock;
using TrafficAccidents.Application.Abstractions.Persistence;
using TrafficAccidents.Application.Common;
using TrafficAccidents.Domain.Accidents;

namespace TrafficAccidents.Application.Accidents.Commands.CreateAccident;

public sealed class CreateAccidentCommandHandler
    : IRequestHandler<CreateAccidentCommand, Result<CreateAccidentResponse>>
{
  private readonly IAccidentRepository _repository;
  private readonly IClock _clock;
  private readonly IValidator<CreateAccidentCommand> _validator;

  public CreateAccidentCommandHandler(
      IAccidentRepository repository,
      IClock clock,
      IValidator<CreateAccidentCommand> validator)
  {
    _repository = repository;
    _clock = clock;
    _validator = validator;
  }

  public async Task<Result<CreateAccidentResponse>> Handle(
      CreateAccidentCommand request,
      CancellationToken ct)
  {
    var validation = await _validator.ValidateAsync(request, ct);
    if (!validation.IsValid)
    {
      var message = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
      return Result<CreateAccidentResponse>.Fail("validation_error", message);
    }

    var accidentType = Enum.IsDefined(typeof(AccidentType), request.AccidentType)
        ? (AccidentType)request.AccidentType
        : AccidentType.Unknown;

    Accident accident;
    try
    {
      accident = Accident.Create(
          eventDateTime: request.EventDateTime,
          department: Department.From(request.Department),
          city: City.From(request.City),
          accidentType: accidentType,
          vehiclesInvolved: request.VehiclesInvolved,
          victims: request.Victims,
          description: request.Description
      );
    }
    catch (Exception ex)
    {
      return Result<CreateAccidentResponse>.Fail("domain_error", ex.Message);
    }

    await _repository.AddAsync(accident, ct);

    return Result<CreateAccidentResponse>.Ok(
        new CreateAccidentResponse(accident.Id.Value)
    );
  }
}
