using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RssReader.Application.Ports;
using RssReader.Domain.Entities;

namespace RssReader.Infrastructure.Persistence;

public sealed class EfArticleRepository : IArticleRepository
{
	private readonly RssReaderDbContext _dbContext;

	public EfArticleRepository(RssReaderDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task AddRangeAsync(IReadOnlyList<Article> articles, CancellationToken cancellationToken)
	{
		await _dbContext.Articles.AddRangeAsync(articles, cancellationToken);
		await _dbContext.SaveChangesAsync(cancellationToken);
	}

	public async Task<IReadOnlyList<Article>> ListAsync(CancellationToken cancellationToken)
	{
		return await _dbContext.Articles
			.AsNoTracking()
			.ToListAsync(cancellationToken);
	}

	public async Task<IReadOnlyList<Article>> ListByFeedAsync(Guid feedId, CancellationToken cancellationToken)
	{
		return await _dbContext.Articles
			.AsNoTracking()
			.Where(article => article.FeedId == feedId)
			.ToListAsync(cancellationToken);
	}

	public async Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
	{
		return await _dbContext.Articles
			.FirstOrDefaultAsync(article => article.Id == id, cancellationToken);
	}

	public async Task UpdateAsync(Article article, CancellationToken cancellationToken)
	{
		_dbContext.Articles.Update(article);
		await _dbContext.SaveChangesAsync(cancellationToken);
	}
}
