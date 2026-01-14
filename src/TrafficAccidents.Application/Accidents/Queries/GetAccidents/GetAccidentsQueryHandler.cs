using FluentValidation;
using MediatR;
using TrafficAccidents.Application.Abstractions.Persistence;
using TrafficAccidents.Application.Common;
using TrafficAccidents.Application.Common.Pagination;

namespace TrafficAccidents.Application.Accidents.Queries.GetAccidents;

public sealed class GetAccidentsQueryHandler
    : IRequestHandler<GetAccidentsQuery, Result<PagedResult<AccidentListItemDto>>>
{
  private readonly IAccidentReadService _readService;
  private readonly IValidator<GetAccidentsQuery> _validator;

  public GetAccidentsQueryHandler(
      IAccidentReadService readService,
      IValidator<GetAccidentsQuery> validator)
  {
    _readService = readService;
    _validator = validator;
  }

  public async Task<Result<PagedResult<AccidentListItemDto>>> Handle(
      GetAccidentsQuery request,
      CancellationToken ct)
  {
    var validation = await _validator.ValidateAsync(request, ct);
    if (!validation.IsValid)
    {
      var msg = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
      return Result<PagedResult<AccidentListItemDto>>.Fail("validation_error", msg);
    }

    var page = new PageRequest(request.Page, request.PageSize);

    var data = await _readService.GetPagedAsync(
        request.Department,
        request.From,
        request.To,
        page,
        ct
    );

    return Result<PagedResult<AccidentListItemDto>>.Ok(data);
  }
}
