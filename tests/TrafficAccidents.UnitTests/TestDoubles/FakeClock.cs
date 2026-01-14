using TrafficAccidents.Application.Abstractions.Clock;

namespace TrafficAccidents.UnitTests.TestDoubles;

public sealed class FakeClock : IClock
{
  public DateTimeOffset UtcNow { get; }

  public FakeClock()
  {
    UtcNow = DateTimeOffset.UtcNow;
  }
}
