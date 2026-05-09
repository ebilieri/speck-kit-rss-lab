namespace RssReader.Application.Ports;

public interface IHtmlSanitizer
{
	string Sanitize(string html);
}
