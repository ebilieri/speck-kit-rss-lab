using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RssReader.Domain.Entities;

namespace RssReader.Infrastructure.Persistence.EntityConfigurations;

public sealed class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
	public void Configure(EntityTypeBuilder<Article> builder)
	{
		builder.HasKey(article => article.Id);

		builder.Property(article => article.Title)
			.HasMaxLength(512)
			.IsRequired();

		builder.Property(article => article.Link)
			.HasMaxLength(1024)
			.IsRequired();

		builder.Property(article => article.SummaryHtml)
			.HasMaxLength(4000);

		builder.Property(article => article.PublishedAt);
		builder.Property(article => article.ImportedAt).IsRequired();
		builder.Property(article => article.IsRead).IsRequired();

		builder.HasIndex(article => article.FeedId);

		builder.HasOne<Feed>()
			.WithMany()
			.HasForeignKey(article => article.FeedId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
