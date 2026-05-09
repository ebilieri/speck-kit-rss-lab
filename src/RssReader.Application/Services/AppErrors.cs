namespace RssReader.Application.Services;

public sealed record AppError(string Code, string Message)
{
	public override string ToString()
	{
		return $"{Code}: {Message}";
	}
}

public static class AppErrors
{
	public static readonly AppError InvalidFeedUrl = new("feed.invalid_url", "Feed URL is invalid.");
	public static readonly AppError DuplicateFeed = new("feed.duplicate", "Feed already subscribed.");
	public static readonly AppError FetchFailed = new("feed.fetch_failed", "Unable to fetch the feed.");
	public static readonly AppError EmptyFeed = new("feed.empty", "Feed contains no articles.");
}
