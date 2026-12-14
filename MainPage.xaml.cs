namespace PokeNotebook
{
    public partial class MainPage : ContentPage
    {
        private static readonly Color ActiveText = Colors.White;
        private static readonly Color InactiveText = Color.FromArgb("#BFE0FF");
        private static readonly Color DpadIdle = Color.FromArgb("#202020");
        private static readonly Color DpadPressed = Color.FromArgb("#505050");

        // 0 = EGG INCUBATOR, 1 = POKÉDEX
        private int _selectedIndex;
        private bool _navigating;

        public MainPage()
        {
            InitializeComponent();
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            var eggActive = _selectedIndex == 0;
            EggCursor.Opacity = eggActive ? 1 : 0;
            DexCursor.Opacity = eggActive ? 0 : 1;
            EggMenuLabel.TextColor = eggActive ? ActiveText : InactiveText;
            DexMenuLabel.TextColor = eggActive ? InactiveText : ActiveText;
            GreenScreenLabel.Text = eggActive ? "EGGS" : "POKEDEX";
        }

        private async Task PressAsync(VisualElement element, BoxView? dpadPart = null)
        {
            if (dpadPart is not null) dpadPart.Color = DpadPressed;
            await element.ScaleToAsync(0.88, 60);
            await element.ScaleToAsync(1.0, 80);
            if (dpadPart is not null) dpadPart.Color = DpadIdle;
        }

        private async void OnDpadUp(object? sender, TappedEventArgs e)
        {
            _selectedIndex = (_selectedIndex + 1) % 2;
            UpdateSelection();
            await PressAsync(DpadUp, DpadUp);
        }

        private async void OnDpadDown(object? sender, TappedEventArgs e)
        {
            _selectedIndex = (_selectedIndex + 1) % 2;
            UpdateSelection();
            await PressAsync(DpadDown, DpadDown);
        }

        private async void OnSelectPressed(object? sender, TappedEventArgs e)
        {
            await PressAsync(SelectButton);
            await NavigateToSelectionAsync();
        }

        private async void OnEggMenuTapped(object? sender, TappedEventArgs e)
        {
            _selectedIndex = 0;
            UpdateSelection();
            await NavigateToSelectionAsync();
        }

        private async void OnDexMenuTapped(object? sender, TappedEventArgs e)
        {
            _selectedIndex = 1;
            UpdateSelection();
            await NavigateToSelectionAsync();
        }

        private async Task NavigateToSelectionAsync()
        {
            if (_navigating) return;
            _navigating = true;
            try
            {
                var route = _selectedIndex == 0 ? AppShell.EggPlannerRoute : AppShell.LoreNotebookRoute;
                await Shell.Current.GoToAsync($"//{route}");
            }
            finally { _navigating = false; }
        }
    }
}
