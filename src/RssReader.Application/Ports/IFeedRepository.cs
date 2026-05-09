using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RssReader.Domain.Entities;
using RssReader.Domain.ValueObjects;

namespace RssReader.Application.Ports;

public interface IFeedRepository
{
	Task<Feed?> GetByUrlAsync(FeedUrl url, CancellationToken cancellationToken);
	Task<IReadOnlyList<Feed>> ListAsync(CancellationToken cancellationToken);
	Task AddAsync(Feed feed, CancellationToken cancellationToken);
}
