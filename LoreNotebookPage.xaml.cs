using PokeNotebook.ViewModels;

namespace PokeNotebook.Views;

public partial class LoreNotebookPage : ContentPage
{
	private readonly LoreNotebookViewModel _viewModel;

	public LoreNotebookPage(LoreNotebookViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.LoadNotesCommand.ExecuteAsync(null);
		if (!_viewModel.QuerySearchRequested && _viewModel.PokemonId == 0)
		{
			await _viewModel.SearchCommand.ExecuteAsync(null);
		}
	}

	private async void OnBackClicked(object? sender, EventArgs e)
	{
		await AppShell.GoHomeAsync();
	}
}