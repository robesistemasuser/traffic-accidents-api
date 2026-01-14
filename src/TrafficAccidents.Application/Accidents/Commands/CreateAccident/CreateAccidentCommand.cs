using MediatR;
using TrafficAccidents.Application.Common;

namespace TrafficAccidents.Application.Accidents.Commands.CreateAccident;

public sealed record CreateAccidentCommand(
    DateTimeOffset EventDateTime,
    string Department,
    string City,
    int AccidentType,
    int VehiclesInvolved,
    int Victims,
    string? Description
) : IRequest<Result<CreateAccidentResponse>>;
