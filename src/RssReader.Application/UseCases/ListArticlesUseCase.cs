using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RssReader.Application.Ports;
using RssReader.Application.Services;
using RssReader.Domain.Entities;

namespace RssReader.Application.UseCases;

public sealed class ListArticlesUseCase
{
	private readonly IArticleRepository _articleRepository;
	private readonly IFeedRepository _feedRepository;

	public ListArticlesUseCase(IArticleRepository articleRepository, IFeedRepository feedRepository)
	{
		_articleRepository = articleRepository;
		_feedRepository = feedRepository;
	}

	public async Task<Result<IReadOnlyList<ArticleListItem>>> ExecuteAsync(Guid? feedId, CancellationToken cancellationToken)
	{
		IReadOnlyList<Article> articles = feedId.HasValue
			? await _articleRepository.ListByFeedAsync(feedId.Value, cancellationToken)
			: await _articleRepository.ListAsync(cancellationToken);

		var feeds = await _feedRepository.ListAsync(cancellationToken);
		var feedMap = feeds.ToDictionary(feed => feed.Id, feed => feed.Title ?? feed.Url.Value);

		var items = articles
			.Select(article => new ArticleListItem(
				article.Id,
				article.FeedId,
				feedMap.TryGetValue(article.FeedId, out var title) ? title : "Unknown feed",
				article.Title,
				article.Link,
				article.PublishedAt,
				article.ImportedAt,
				article.IsRead,
				article.SummaryHtml))
			.OrderByDescending(item => item.PublishedAt ?? item.ImportedAt)
			.ThenByDescending(item => item.ImportedAt)
			.ToList();

		return Result<IReadOnlyList<ArticleListItem>>.Success(items);
	}
}

public sealed record ArticleListItem(
	Guid Id,
	Guid FeedId,
	string FeedTitle,
	string Title,
	string Link,
	DateTimeOffset? PublishedAt,
	DateTimeOffset ImportedAt,
	bool IsRead,
	string? SummaryHtml);
