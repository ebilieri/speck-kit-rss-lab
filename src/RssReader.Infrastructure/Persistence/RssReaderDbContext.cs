using Microsoft.EntityFrameworkCore;
using RssReader.Domain.Entities;
using RssReader.Infrastructure.Persistence.EntityConfigurations;

namespace RssReader.Infrastructure.Persistence;

public sealed class RssReaderDbContext : DbContext
{
	public RssReaderDbContext(DbContextOptions<RssReaderDbContext> options) : base(options)
	{
	}

	public DbSet<Feed> Feeds => Set<Feed>();
	public DbSet<Article> Articles => Set<Article>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfiguration(new FeedConfiguration());
		modelBuilder.ApplyConfiguration(new ArticleConfiguration());
	}
}
