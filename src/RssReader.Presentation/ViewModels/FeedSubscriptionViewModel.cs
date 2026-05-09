using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Extensions.Logging;
using RssReader.Application.Ports;
using RssReader.Application.UseCases;

namespace RssReader.Presentation.ViewModels;

public sealed class FeedSubscriptionViewModel : ViewModelBase
{
	private readonly SubscribeFeedUseCase _subscribeFeedUseCase;
	private readonly IFeedRepository _feedRepository;
	private readonly ILogger<FeedSubscriptionViewModel> _logger;
	private string _feedUrl = string.Empty;
	private string? _statusMessage;
	private bool _isBusy;

	public FeedSubscriptionViewModel(
		SubscribeFeedUseCase subscribeFeedUseCase,
		IFeedRepository feedRepository,
		Microsoft.Extensions.Logging.ILogger<FeedSubscriptionViewModel> logger)
	{
		_subscribeFeedUseCase = subscribeFeedUseCase;
		_feedRepository = feedRepository;
		_logger = logger;
		Feeds = new ObservableCollection<FeedListItem>();

		SubscribeCommand = new Command(async () => await SubscribeAsync(), () => !IsBusy);
		RefreshCommand = new Command(async () => await LoadFeedsAsync(), () => !IsBusy);
	}

	public ObservableCollection<FeedListItem> Feeds { get; }
	public ICommand SubscribeCommand { get; }
	public ICommand RefreshCommand { get; }

	public string FeedUrl
	{
		get => _feedUrl;
		set => SetProperty(ref _feedUrl, value);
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
				((Command)SubscribeCommand).ChangeCanExecute();
				((Command)RefreshCommand).ChangeCanExecute();
			}
		}
	}

	public Task InitializeAsync()
	{
		return LoadFeedsAsync();
	}

	private async Task SubscribeAsync()
	{
		if (IsBusy)
		{
			return;
		}

		IsBusy = true;
		StatusMessage = null;

		try
		{
			var result = await _subscribeFeedUseCase.ExecuteAsync(FeedUrl, CancellationToken.None);
			if (!result.IsSuccess)
			{
				_logger.LogWarning("Feed subscription failed: {Error}", result.Errors.Count > 0 ? result.Errors[0].Code : "unknown");
				StatusMessage = result.Errors.Count > 0 ? result.Errors[0].Message : "Unable to subscribe.";
				return;
			}

			FeedUrl = string.Empty;
			StatusMessage = "Feed subscribed successfully.";
			await LoadFeedsAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Unexpected error subscribing to feed");
			StatusMessage = "An unexpected error occurred. Please try again.";
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async Task LoadFeedsAsync()
	{
		if (IsBusy)
		{
			return;
		}

		IsBusy = true;
		StatusMessage = null;

		try
		{
			Feeds.Clear();
			var feeds = await _feedRepository.ListAsync(CancellationToken.None);
			foreach (var feed in feeds)
			{
				Feeds.Add(new FeedListItem(feed.Id, feed.Title ?? feed.Url.Value, feed.Url.Value));
			}
		}
		finally
		{
			IsBusy = false;
		}
	}
}

public sealed record FeedListItem(System.Guid Id, string Title, string Url);
