using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RssReader.Domain.Entities;

namespace RssReader.Application.Ports;

public interface IArticleRepository
{
	Task AddRangeAsync(IReadOnlyList<Article> articles, CancellationToken cancellationToken);
	Task<IReadOnlyList<Article>> ListAsync(CancellationToken cancellationToken);
	Task<IReadOnlyList<Article>> ListByFeedAsync(Guid feedId, CancellationToken cancellationToken);
	Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
	Task UpdateAsync(Article article, CancellationToken cancellationToken);
}
