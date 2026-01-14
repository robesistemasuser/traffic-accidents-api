using TrafficAccidents.Application.Accidents.Commands.CreateAccident;
using TrafficAccidents.Domain.Accidents;
using TrafficAccidents.UnitTests.TestDoubles;
using Xunit;

namespace TrafficAccidents.UnitTests.Application;

public class CreateAccidentHandlerTests
{
  [Fact]
  public async Task Handle_Should_Save_Accident()
  {
    // Arrange
    var repository = new FakeAccidentRepository();
    var clock = new FakeClock();
    var validator = new FakeCreateAccidentValidator();

    var handler = new CreateAccidentCommandHandler(
        repository,
        clock,
        validator
    );

    var command = new CreateAccidentCommand(
        EventDateTime: clock.UtcNow,
        Department: "Cundinamarca",
        City: "Mosquera",
        AccidentType: (int)AccidentType.Choque,
        VehiclesInvolved: 2,
        Victims: 0,
        Description: "Prueba"
    );

    // Act
    var result = await handler.Handle(command, CancellationToken.None);

    // Assert
    Assert.True(result.IsSuccess);
    Assert.Single(repository.StoredAccidents);
  }
}
