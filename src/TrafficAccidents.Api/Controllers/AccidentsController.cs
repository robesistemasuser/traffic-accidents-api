using MediatR;
using Microsoft.AspNetCore.Mvc;
using TrafficAccidents.Application.Accidents.Commands.CreateAccident;
using TrafficAccidents.Application.Accidents.Queries.GetAccidents;

namespace TrafficAccidents.Api.Controllers;

[ApiController]
[Route("api/accidents")]
public sealed class AccidentsController : ControllerBase
{
  private readonly IMediator _mediator;

  public AccidentsController(IMediator mediator)
  {
    _mediator = mediator;
  }

  /// <summary>
  /// Registra un nuevo siniestro vial
  /// </summary>
  [HttpPost]
  [ProducesResponseType(StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Create(
      [FromBody] CreateAccidentCommand command,
      CancellationToken ct)
  {
    var result = await _mediator.Send(command, ct);

    if (!result.IsSuccess)
      return BadRequest(result.Error);

    return CreatedAtAction(
        nameof(Get),
        new { id = result.Value!.Id },
        result.Value);
  }

  /// <summary>
  /// Consulta siniestros con filtros y paginación
  /// </summary>
  [HttpGet]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<IActionResult> Get(
      [FromQuery] string? department,
      [FromQuery] DateOnly? from,
      [FromQuery] DateOnly? to,
      [FromQuery] int page = 1,
      [FromQuery] int pageSize = 20,
      CancellationToken ct = default)
  {
    var query = new GetAccidentsQuery(
        department,
        from,
        to,
        page,
        pageSize);

    var result = await _mediator.Send(query, ct);

    if (!result.IsSuccess)
      return BadRequest(result.Error);

    return Ok(result.Value);
  }
}
