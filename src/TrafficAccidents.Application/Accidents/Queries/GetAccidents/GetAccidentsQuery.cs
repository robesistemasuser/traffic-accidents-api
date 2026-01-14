using MediatR;
using TrafficAccidents.Application.Common;
using TrafficAccidents.Application.Common.Pagination;

namespace TrafficAccidents.Application.Accidents.Queries.GetAccidents;

public sealed record GetAccidentsQuery(
    string? Department,
    DateOnly? From,
    DateOnly? To,
    int Page = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<AccidentListItemDto>>>;
