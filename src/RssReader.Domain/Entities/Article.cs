using System;

namespace RssReader.Domain.Entities;

public sealed class Article
{
	public Guid Id { get; private set; }
	public Guid FeedId { get; private set; }
	public string Title { get; private set; }
	public string Link { get; private set; }
	public DateTimeOffset? PublishedAt { get; private set; }
	public DateTimeOffset ImportedAt { get; private set; }
	public string? SummaryHtml { get; private set; }
	public bool IsRead { get; private set; }

	private Article()
	{
		Id = Guid.Empty;
		FeedId = Guid.Empty;
		Title = string.Empty;
		Link = string.Empty;
		ImportedAt = DateTimeOffset.MinValue;
	}

	public Article(
		Guid id,
		Guid feedId,
		string title,
		string link,
		DateTimeOffset? publishedAt,
		DateTimeOffset importedAt,
		string? summaryHtml,
		bool isRead)
	{
		Id = id == Guid.Empty ? throw new ArgumentException("Article Id cannot be empty.", nameof(id)) : id;
		FeedId = feedId == Guid.Empty ? throw new ArgumentException("Feed Id cannot be empty.", nameof(feedId)) : feedId;
		Title = string.IsNullOrWhiteSpace(title) ? throw new ArgumentException("Title is required.", nameof(title)) : title.Trim();
		Link = string.IsNullOrWhiteSpace(link) ? throw new ArgumentException("Link is required.", nameof(link)) : link.Trim();
		PublishedAt = publishedAt;
		ImportedAt = importedAt;
		SummaryHtml = string.IsNullOrWhiteSpace(summaryHtml) ? null : summaryHtml.Trim();
		IsRead = isRead;
	}

	public void MarkRead(bool isRead)
	{
		IsRead = isRead;
	}
}
