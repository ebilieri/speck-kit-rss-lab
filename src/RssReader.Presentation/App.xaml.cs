using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RssReader.Application.Ports;
using RssReader.Infrastructure.Persistence;

namespace RssReader.Presentation;

public partial class App : Microsoft.Maui.Controls.Application
{
	private readonly AppShell _appShell;
	private readonly DatabaseInitializer _databaseInitializer;
	private readonly IFeedRepository _feedRepository;
	private readonly IArticleRepository _articleRepository;
	private readonly ILogger<App> _logger;

	public App(
		AppShell appShell,
		DatabaseInitializer databaseInitializer,
		IFeedRepository feedRepository,
		IArticleRepository articleRepository,
		ILogger<App> logger)
	{
		_appShell = appShell;
		_databaseInitializer = databaseInitializer;
		_feedRepository = feedRepository;
		_articleRepository = articleRepository;
		_logger = logger;
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		_ = InitializeAsync();
		return new Window(_appShell);
	}

	private async Task InitializeAsync()
	{
		try
		{
			await _databaseInitializer.InitializeAsync(CancellationToken.None);
			var feeds = await _feedRepository.ListAsync(CancellationToken.None);
			var articles = await _articleRepository.ListAsync(CancellationToken.None);
			_logger.LogInformation("Loaded {FeedCount} feeds and {ArticleCount} articles from local storage", feeds.Count, articles.Count);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to initialize local storage");
		}
	}
}