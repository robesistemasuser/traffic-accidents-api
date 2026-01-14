namespace TrafficAccidents.Application.Accidents.Queries.GetAccidents;

public sealed record AccidentListItemDto(
    Guid Id,
    DateTimeOffset EventDateTime,
    string Department,
    string City,
    string AccidentType,
    int VehiclesInvolved,
    int Victims,
    string? Description
);
