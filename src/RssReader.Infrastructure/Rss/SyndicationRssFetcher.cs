using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using RssReader.Application.Ports;

namespace RssReader.Infrastructure.Rss;

public sealed class SyndicationRssFetcher : IRssFetcher
{
	private readonly HttpClient _httpClient;
	private readonly Microsoft.Extensions.Logging.ILogger<SyndicationRssFetcher> _logger;

	public SyndicationRssFetcher(
		HttpClient httpClient,
		Microsoft.Extensions.Logging.ILogger<SyndicationRssFetcher> logger)
	{
		_httpClient = httpClient;
		_logger = logger;
	}

	public async Task<RssFetchResult> FetchAsync(string url, CancellationToken cancellationToken)
	{
		_logger.LogInformation("Fetching feed from {FeedUrl}", url);
		using var response = await _httpClient.GetAsync(url, cancellationToken);
		response.EnsureSuccessStatusCode();

		await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

		var settings = new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit,
			XmlResolver = null
		};

		using var reader = XmlReader.Create(stream, settings);
		var feed = SyndicationFeed.Load(reader);

		if (feed is null)
		{
			return new RssFetchResult(null, Array.Empty<RssItem>());
		}

		var items = feed.Items
			.Select(item => new RssItem(
				item.Title?.Text ?? string.Empty,
				item.Links.FirstOrDefault()?.Uri?.ToString() ?? string.Empty,
				item.Summary?.Text,
				item.PublishDate != DateTimeOffset.MinValue ? item.PublishDate : null))
			.ToList();

		_logger.LogInformation("Fetched {ItemCount} items from {FeedUrl}", items.Count, url);

		return new RssFetchResult(feed.Title?.Text, items);
	}
}
