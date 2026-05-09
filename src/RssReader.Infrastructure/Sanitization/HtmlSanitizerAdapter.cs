using Ganss.Xss;
using RssReader.Application.Ports;

namespace RssReader.Infrastructure.Sanitization;

public sealed class HtmlSanitizerAdapter : IHtmlSanitizer
{
	private readonly HtmlSanitizer _sanitizer = new();

	public string Sanitize(string html)
	{
		return _sanitizer.Sanitize(html);
	}
}
