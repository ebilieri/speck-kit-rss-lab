using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RssReader.Domain.Entities;
using RssReader.Domain.ValueObjects;

namespace RssReader.Infrastructure.Persistence.EntityConfigurations;

public sealed class FeedConfiguration : IEntityTypeConfiguration<Feed>
{
	public void Configure(EntityTypeBuilder<Feed> builder)
	{
		builder.HasKey(feed => feed.Id);

		var urlConverter = new ValueConverter<FeedUrl, string>(
			url => url.Value,
			value => ParseFeedUrl(value));

		builder.Property(feed => feed.Url)
			.HasConversion(urlConverter)
			.HasMaxLength(512)
			.IsRequired();

		builder.Property(feed => feed.Title)
			.HasMaxLength(256);

		builder.Property(feed => feed.LastFetchedAt);

		builder.HasIndex(feed => feed.Url).IsUnique();
	}

	private static FeedUrl ParseFeedUrl(string value)
	{
		if (!FeedUrl.TryCreate(value, out var url, out _))
			throw new InvalidOperationException("Invalid feed URL in database.");
		return url!;
	}
}
