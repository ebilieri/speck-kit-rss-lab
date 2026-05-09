using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;
using RssReader.Application.Ports;
using RssReader.Application.UseCases;
using RssReader.Infrastructure.Persistence;
using RssReader.Infrastructure.Rss;
using RssReader.Infrastructure.Sanitization;
using RssReader.Infrastructure.Time;
using RssReader.Presentation.ViewModels;
using RssReader.Presentation.Views;

namespace RssReader.Presentation;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton(_ =>
		{
			var client = new HttpClient();
			client.DefaultRequestHeaders.UserAgent.ParseAdd(
				"Mozilla/5.0 (compatible; RssReader/1.0; +https://github.com/ebilieri/speck-kit-rss-lab)");
			return client;
		});
		builder.Services.AddSingleton<IClock, SystemClock>();
		builder.Services.AddSingleton<IRssFetcher, SyndicationRssFetcher>();
		builder.Services.AddSingleton<IHtmlSanitizer, HtmlSanitizerAdapter>();
		builder.Services.AddTransient<DatabaseInitializer>();

		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "rssreader.db");
		builder.Services.AddDbContext<RssReaderDbContext>(options =>
			options.UseSqlite($"Data Source={dbPath}"));

		builder.Services.AddTransient<IFeedRepository, EfFeedRepository>();
		builder.Services.AddTransient<IArticleRepository, EfArticleRepository>();

		builder.Services.AddTransient<SubscribeFeedUseCase>();
		builder.Services.AddTransient<ListArticlesUseCase>();
		builder.Services.AddTransient<ToggleArticleReadUseCase>();

		builder.Services.AddTransient<FeedSubscriptionViewModel>();
		builder.Services.AddTransient<ArticleListViewModel>();
		builder.Services.AddTransient<FeedSubscriptionPage>();
		builder.Services.AddTransient<ArticleListPage>();
		builder.Services.AddSingleton<AppShell>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
