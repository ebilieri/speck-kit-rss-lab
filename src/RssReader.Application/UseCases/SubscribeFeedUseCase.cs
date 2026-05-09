using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RssReader.Application.Ports;
using RssReader.Application.Services;
using RssReader.Domain.Entities;
using RssReader.Domain.ValueObjects;

namespace RssReader.Application.UseCases;

public sealed class SubscribeFeedUseCase
{
	private readonly IFeedRepository _feedRepository;
	private readonly IArticleRepository _articleRepository;
	private readonly IRssFetcher _rssFetcher;
	private readonly IHtmlSanitizer _sanitizer;
	private readonly IClock _clock;
	private readonly ILogger<SubscribeFeedUseCase> _logger;

	public SubscribeFeedUseCase(
		IFeedRepository feedRepository,
		IArticleRepository articleRepository,
		IRssFetcher rssFetcher,
		IHtmlSanitizer sanitizer,
		IClock clock,
		ILogger<SubscribeFeedUseCase> logger)
	{
		_feedRepository = feedRepository;
		_articleRepository = articleRepository;
		_rssFetcher = rssFetcher;
		_sanitizer = sanitizer;
		_clock = clock;
		_logger = logger;
	}

	public async Task<Result<SubscribeFeedResult>> ExecuteAsync(string url, CancellationToken cancellationToken)
	{
		if (!FeedUrl.TryCreate(url, out var feedUrl, out _))
		{
			return Result<SubscribeFeedResult>.Failure(AppErrors.InvalidFeedUrl);
		}

		var existing = await _feedRepository.GetByUrlAsync(feedUrl!, cancellationToken);
		if (existing is not null)
		{
			return Result<SubscribeFeedResult>.Failure(AppErrors.DuplicateFeed);
		}

		RssFetchResult fetchResult;
		try
		{
			fetchResult = await _rssFetcher.FetchAsync(feedUrl!.Value, cancellationToken);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Feed fetch failed for {Url}: {ExceptionType} - {Message}",
				feedUrl!.Value, ex.GetType().Name, ex.Message);
			return Result<SubscribeFeedResult>.Failure(AppErrors.FetchFailed);
		}

		var now = _clock.UtcNow;
		var feed = new Feed(Guid.NewGuid(), feedUrl!, fetchResult.FeedTitle, now);

		var articles = fetchResult.Items
			.Where(item => !string.IsNullOrWhiteSpace(item.Title) && !string.IsNullOrWhiteSpace(item.Link))
			.Select(item => new Article(
				Guid.NewGuid(),
				feed.Id,
				item.Title,
				item.Link,
				item.PublishedAt,
				now,
				string.IsNullOrWhiteSpace(item.SummaryHtml) ? null : _sanitizer.Sanitize(item.SummaryHtml),
				isRead: false))
			.ToList();

		await _feedRepository.AddAsync(feed, cancellationToken);
		if (articles.Count > 0)
		{
			await _articleRepository.AddRangeAsync(articles, cancellationToken);
		}

		return Result<SubscribeFeedResult>.Success(new SubscribeFeedResult(feed.Id, feed.Title, articles.Count));
	}
}

public sealed record SubscribeFeedResult(Guid FeedId, string? FeedTitle, int ArticleCount);
