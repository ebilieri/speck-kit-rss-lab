using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace RssReader.Application.Ports;

public interface IRssFetcher
{
	Task<RssFetchResult> FetchAsync(string url, CancellationToken cancellationToken);
}

public sealed record RssFetchResult(string? FeedTitle, IReadOnlyList<RssItem> Items);

public sealed record RssItem(
	string Title,
	string Link,
	string? SummaryHtml,
	System.DateTimeOffset? PublishedAt);
