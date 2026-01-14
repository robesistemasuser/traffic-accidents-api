using TrafficAccidents.Application.Accidents.Queries.GetAccidents;
using TrafficAccidents.Application.Common.Pagination;

namespace TrafficAccidents.Application.Abstractions.Persistence;

public interface IAccidentReadService
{
  Task<PagedResult<AccidentListItemDto>> GetPagedAsync(
      string? department,
      DateOnly? from,
      DateOnly? to,
      PageRequest page,
      CancellationToken ct);
}
