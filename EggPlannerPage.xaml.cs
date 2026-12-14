using PokeNotebook.ViewModels;
using PokeNotebook.Models;

namespace PokeNotebook.Views;

public partial class EggPlannerPage : ContentPage
{
	private readonly EggPlannerViewModel _viewModel;
	private bool _hasLoadedEggs;

	public EggPlannerPage(EggPlannerViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_hasLoadedEggs) return;
		_hasLoadedEggs = true;
		await _viewModel.LoadEggsCommand.ExecuteAsync(null);
	}

	private async void OnBackClicked(object? sender, EventArgs e) => await AppShell.GoHomeAsync();
}