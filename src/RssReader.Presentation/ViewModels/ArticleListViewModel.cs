using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using RssReader.Application.Ports;
using RssReader.Application.UseCases;

namespace RssReader.Presentation.ViewModels;

public sealed class ArticleListViewModel : ViewModelBase
{
	private readonly ListArticlesUseCase _listArticlesUseCase;
	private readonly ToggleArticleReadUseCase _toggleArticleReadUseCase;
	private readonly IFeedRepository _feedRepository;
	private readonly ILogger<ArticleListViewModel> _logger;
	private bool _isBusy;
	private string? _statusMessage;
	private FeedFilterItem? _selectedFeedFilter;

	public ArticleListViewModel(
		ListArticlesUseCase listArticlesUseCase,
		ToggleArticleReadUseCase toggleArticleReadUseCase,
		IFeedRepository feedRepository,
		Microsoft.Extensions.Logging.ILogger<ArticleListViewModel> logger)
	{
		_listArticlesUseCase = listArticlesUseCase;
		_toggleArticleReadUseCase = toggleArticleReadUseCase;
		_feedRepository = feedRepository;
		_logger = logger;

		Feeds = new ObservableCollection<FeedFilterItem>();
		Articles = new ObservableCollection<ArticleListItemView>();
		RefreshCommand = new Command(async () => await LoadArticlesAsync(), () => !IsBusy);
		ToggleReadCommand = new Command<Guid>(async id => await ToggleReadAsync(id), _ => !IsBusy);
	}

	public ObservableCollection<FeedFilterItem> Feeds { get; }
	public ObservableCollection<ArticleListItemView> Articles { get; }
	public ICommand RefreshCommand { get; }
	public ICommand ToggleReadCommand { get; }

	public FeedFilterItem? SelectedFeedFilter
	{
		get => _selectedFeedFilter;
		set
		{
			if (SetProperty(ref _selectedFeedFilter, value))
			{
				_ = LoadArticlesAsync();
			}
		}
	}

	public string? StatusMessage
	{
		get => _statusMessage;
		private set => SetProperty(ref _statusMessage, value);
	}

	public bool IsBusy
	{
		get => _isBusy;
		private set
		{
			if (SetProperty(ref _isBusy, value))
			{
				((Command)RefreshCommand).ChangeCanExecute();
				((Command)ToggleReadCommand).ChangeCanExecute();
			}
		}
	}

	public async Task InitializeAsync()
	{
		await LoadFeedsAsync();
		await LoadArticlesAsync();
	}

	private async Task LoadFeedsAsync()
	{
		Feeds.Clear();
		Feeds.Add(FeedFilterItem.All);

		var feeds = await _feedRepository.ListAsync(CancellationToken.None);
		foreach (var feed in feeds)
		{
			Feeds.Add(new FeedFilterItem(feed.Id, feed.Title ?? feed.Url.Value));
		}

		SelectedFeedFilter = Feeds.Count > 0 ? Feeds[0] : null;
	}

	private async Task LoadArticlesAsync()
	{
		if (IsBusy)
		{
			return;
		}

		IsBusy = true;
		StatusMessage = null;

		try
		{
			Articles.Clear();
			var feedId = SelectedFeedFilter?.Id;
			var result = await _listArticlesUseCase.ExecuteAsync(feedId, CancellationToken.None);
			if (!result.IsSuccess)
			{
				StatusMessage = result.Errors.Count > 0 ? result.Errors[0].Message : "Unable to load articles.";
				return;
			}

			foreach (var item in result.Value ?? Array.Empty<ArticleListItem>())
			{
				Articles.Add(new ArticleListItemView(item));
			}
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async Task ToggleReadAsync(Guid articleId)
	{
		if (IsBusy)
		{
			return;
		}

		IsBusy = true;
		try
		{
			var result = await _toggleArticleReadUseCase.ExecuteAsync(articleId, CancellationToken.None);
			if (!result.IsSuccess)
			{
				_logger.LogWarning("Failed to toggle article {ArticleId}", articleId);
				StatusMessage = result.Errors.Count > 0 ? result.Errors[0].Message : "Unable to update article.";
				return;
			}

			await LoadArticlesAsync();
		}
		finally
		{
			IsBusy = false;
		}
	}
}

public sealed record FeedFilterItem(System.Guid? Id, string Title)
{
	public static FeedFilterItem All { get; } = new(null, "All feeds");
}

public sealed class ArticleListItemView
{
	public ArticleListItemView(ArticleListItem item)
	{
		Id = item.Id;
		FeedTitle = item.FeedTitle;
		Title = item.Title;
		Link = item.Link;
		PublishedAt = item.PublishedAt ?? item.ImportedAt;
		IsRead = item.IsRead;
		SummaryHtml = item.SummaryHtml;
	}

	public System.Guid Id { get; }
	public string FeedTitle { get; }
	public string Title { get; }
	public string Link { get; }
	public System.DateTimeOffset PublishedAt { get; }
	public bool IsRead { get; }
	public string? SummaryHtml { get; }
}
