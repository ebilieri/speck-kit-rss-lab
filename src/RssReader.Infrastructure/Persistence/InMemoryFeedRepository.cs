using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RssReader.Application.Ports;
using RssReader.Domain.Entities;
using RssReader.Domain.ValueObjects;

namespace RssReader.Infrastructure.Persistence;

public sealed class InMemoryFeedRepository : IFeedRepository
{
	private readonly Dictionary<Guid, Feed> _feeds = new();
	private readonly Dictionary<string, Guid> _feedByUrl = new(StringComparer.OrdinalIgnoreCase);
	private readonly SemaphoreSlim _gate = new(1, 1);

	public async Task<Feed?> GetByUrlAsync(FeedUrl url, CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			return _feedByUrl.TryGetValue(url.Value, out var id) && _feeds.TryGetValue(id, out var feed)
				? feed
				: null;
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task<IReadOnlyList<Feed>> ListAsync(CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			return _feeds.Values.OrderBy(feed => feed.Title ?? feed.Url.Value).ToList();
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task AddAsync(Feed feed, CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			_feeds[feed.Id] = feed;
			_feedByUrl[feed.Url.Value] = feed.Id;
		}
		finally
		{
			_gate.Release();
		}
	}
}
