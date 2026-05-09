using RssReader.Presentation.ViewModels;

namespace RssReader.Presentation.Views;

public partial class ArticleListPage : ContentPage
{
	private readonly ArticleListViewModel _viewModel;

	public ArticleListPage(ArticleListViewModel viewModel)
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
