using System;
using System.Threading;
using System.Threading.Tasks;
using RssReader.Application.Ports;
using RssReader.Application.Services;

namespace RssReader.Application.UseCases;

public sealed class ToggleArticleReadUseCase
{
	private readonly IArticleRepository _articleRepository;
	private readonly Microsoft.Extensions.Logging.ILogger<ToggleArticleReadUseCase> _logger;

	public ToggleArticleReadUseCase(
		IArticleRepository articleRepository,
		Microsoft.Extensions.Logging.ILogger<ToggleArticleReadUseCase> logger)
	{
		_articleRepository = articleRepository;
		_logger = logger;
	}

	public async Task<Result> ExecuteAsync(Guid articleId, CancellationToken cancellationToken)
	{
		var article = await _articleRepository.GetByIdAsync(articleId, cancellationToken);
		if (article is null)
		{
			_logger.LogWarning("Attempted to toggle read for missing article {ArticleId}", articleId);
			return Result.Failure(new AppError("article.not_found", "Article not found."));
		}

		article.MarkRead(!article.IsRead);
		await _articleRepository.UpdateAsync(article, cancellationToken);
		_logger.LogInformation("Article {ArticleId} marked as {ReadState}", articleId, article.IsRead ? "read" : "unread");

		return Result.Success();
	}
}
