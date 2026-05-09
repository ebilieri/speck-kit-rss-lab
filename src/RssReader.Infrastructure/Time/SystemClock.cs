using System;
using RssReader.Application.Ports;

namespace RssReader.Infrastructure.Time;

public sealed class SystemClock : IClock
{
	public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
