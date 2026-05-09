using System;
using RssReader.Domain.ValueObjects;

namespace RssReader.Domain.Entities;

public sealed class Feed
{
	public Guid Id { get; private set; }
	public FeedUrl Url { get; private set; }
	public string? Title { get; private set; }
	public DateTimeOffset? LastFetchedAt { get; private set; }

	private Feed()
	{
		Id = Guid.Empty;
		Url = null!;
	}

	public Feed(Guid id, FeedUrl url, string? title, DateTimeOffset? lastFetchedAt)
	{
		Id = id == Guid.Empty ? throw new ArgumentException("Feed Id cannot be empty.", nameof(id)) : id;
		Url = url ?? throw new ArgumentNullException(nameof(url));
		Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
		LastFetchedAt = lastFetchedAt;
	}

	public void UpdateTitle(string? title)
	{
		Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
	}

	public void UpdateLastFetched(DateTimeOffset fetchedAt)
	{
		LastFetchedAt = fetchedAt;
	}
}
