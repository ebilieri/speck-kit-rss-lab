using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RssReader.Application.Ports;
using RssReader.Domain.Entities;

namespace RssReader.Infrastructure.Persistence;

public sealed class InMemoryArticleRepository : IArticleRepository
{
	private readonly Dictionary<Guid, Article> _articles = new();
	private readonly SemaphoreSlim _gate = new(1, 1);

	public async Task AddRangeAsync(IReadOnlyList<Article> articles, CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			foreach (var article in articles)
			{
				_articles[article.Id] = article;
			}
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task<IReadOnlyList<Article>> ListAsync(CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			return _articles.Values.ToList();
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task<IReadOnlyList<Article>> ListByFeedAsync(Guid feedId, CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			return _articles.Values.Where(article => article.FeedId == feedId).ToList();
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task<Article?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			return _articles.TryGetValue(id, out var article) ? article : null;
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task UpdateAsync(Article article, CancellationToken cancellationToken)
	{
		await _gate.WaitAsync(cancellationToken);
		try
		{
			_articles[article.Id] = article;
		}
		finally
		{
			_gate.Release();
		}
	}
}
