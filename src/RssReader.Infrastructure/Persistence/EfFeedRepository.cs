using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RssReader.Application.Ports;
using RssReader.Domain.Entities;
using RssReader.Domain.ValueObjects;

namespace RssReader.Infrastructure.Persistence;

public sealed class EfFeedRepository : IFeedRepository
{
	private readonly RssReaderDbContext _dbContext;

	public EfFeedRepository(RssReaderDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<Feed?> GetByUrlAsync(FeedUrl url, CancellationToken cancellationToken)
	{
		var urlValue = url.Value;
		return await _dbContext.Feeds
			.AsNoTracking()
			.FirstOrDefaultAsync(feed => EF.Property<string>(feed, "Url") == urlValue, cancellationToken);
	}

	public async Task<IReadOnlyList<Feed>> ListAsync(CancellationToken cancellationToken)
	{
		return await _dbContext.Feeds
			.AsNoTracking()
			.OrderBy(feed => feed.Title ?? feed.Url.Value)
			.ToListAsync(cancellationToken);
	}

	public async Task AddAsync(Feed feed, CancellationToken cancellationToken)
	{
		await _dbContext.Feeds.AddAsync(feed, cancellationToken);
		await _dbContext.SaveChangesAsync(cancellationToken);
	}
}
