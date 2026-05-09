using RssReader.Presentation.ViewModels;

namespace RssReader.Presentation.Views;

public partial class FeedSubscriptionPage : ContentPage
{
	private readonly FeedSubscriptionViewModel _viewModel;

	public FeedSubscriptionPage(FeedSubscriptionViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.InitializeAsync();
	}
}
