using Microsoft.EntityFrameworkCore;
using TrafficAccidents.Application.Abstractions.Persistence;
using TrafficAccidents.Application.Accidents.Queries.GetAccidents;
using TrafficAccidents.Application.Common.Pagination;
using TrafficAccidents.Domain.Accidents;

namespace TrafficAccidents.Infrastructure.Persistence.Read;

public sealed class AccidentReadService : IAccidentReadService
{
  private readonly AppDbContext _db;

  public AccidentReadService(AppDbContext db)
  {
    _db = db;
  }

  public async Task<PagedResult<AccidentListItemDto>> GetPagedAsync(
      string? department,
      DateOnly? from,
      DateOnly? to,
      PageRequest page,
      CancellationToken ct)
  {
    var query = _db.Accidents
        .AsNoTracking()
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(department))
    {
      var dep = department.Trim();
      query = query.Where(x => x.Department == dep);
    }

    if (from.HasValue)
    {
      var fromDate = from.Value.ToDateTime(TimeOnly.MinValue);
      var fromDto = new DateTimeOffset(fromDate, TimeSpan.Zero);
      query = query.Where(x => x.EventDateTime >= fromDto);
    }

    if (to.HasValue)
    {
      var toDate = to.Value.ToDateTime(TimeOnly.MaxValue);
      var toDto = new DateTimeOffset(toDate, TimeSpan.Zero);
      query = query.Where(x => x.EventDateTime <= toDto);
    }

    var total = await query.CountAsync(ct);


    var entities = await query
        .OrderByDescending(x => x.EventDateTime)
        .Skip(page.Skip)
        .Take(page.PageSize)
        .ToListAsync(ct);


    var items = entities
        .Select(x => new AccidentListItemDto(
            x.Id,
            x.EventDateTime,
            x.Department,
            x.City,
            Enum.IsDefined((AccidentType)x.AccidentType)
                ? ((AccidentType)x.AccidentType).ToString()
                : AccidentType.Unknown.ToString(),
            x.VehiclesInvolved,
            x.Victims,
            x.Description
        ))
        .ToList();

    return new PagedResult<AccidentListItemDto>(
        items,
        page.Page,
        page.PageSize,
        total
    );
  }
}
