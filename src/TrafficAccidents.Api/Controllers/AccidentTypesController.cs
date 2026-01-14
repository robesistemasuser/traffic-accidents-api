using Microsoft.AspNetCore.Mvc;
using TrafficAccidents.Domain.Accidents;

namespace TrafficAccidents.Api.Controllers;

[ApiController]
[Route("api/accident-types")]
public sealed class AccidentTypesController : ControllerBase
{
  [HttpGet]
  public IActionResult GetAccidentTypes()
  {
    var types = Enum.GetValues<AccidentType>()
        .Select(t => new
        {
          Id = (int)t,
          Name = t.ToString()
        });

    return Ok(types);
  }
}
