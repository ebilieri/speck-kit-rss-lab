using System;

namespace RssReader.Application.Ports;

public interface IClock
{
	DateTimeOffset UtcNow { get; }
}
