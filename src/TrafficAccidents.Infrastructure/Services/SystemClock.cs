using TrafficAccidents.Application.Abstractions.Clock;

namespace TrafficAccidents.Infrastructure.Services;

public sealed class SystemClock : IClock
{
  public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
