using TrafficAccidents.Domain.Accidents;
using TrafficAccidents.Domain.Common;
using Xunit;

namespace TrafficAccidents.UnitTests.Domain;

public class AccidentTests
{
  [Fact]
  public void Create_Should_Create_Valid_Accident()
  {
    // Arrange
    var eventDateTime = DateTimeOffset.UtcNow;

    // Act
    var accident = Accident.Create(
        eventDateTime: eventDateTime,
        department: Department.From("Cundinamarca"),
        city: City.From("Mosquera"),
        accidentType: AccidentType.Choque,
        vehiclesInvolved: 2,
        victims: 0,
        description: "Test"
    );

    // Assert
    Assert.NotNull(accident.Id);
    Assert.Equal(AccidentType.Choque, accident.AccidentType);
    Assert.Equal("Cundinamarca", accident.Department.Value);
    Assert.Equal("Mosquera", accident.City.Value);
  }

  [Fact]
  public void Create_Should_Throw_When_Vehicles_Is_Zero()
  {
    // Act & Assert
    Assert.Throws<DomainException>(() =>
        Accident.Create(
            eventDateTime: DateTimeOffset.UtcNow,
            department: Department.From("Cundinamarca"),
            city: City.From("Mosquera"),
            accidentType: AccidentType.Choque,
            vehiclesInvolved: 0,
            victims: 0,
            description: null
        )
    );
  }
}
