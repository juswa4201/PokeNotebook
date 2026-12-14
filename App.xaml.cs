using Microsoft.Extensions.DependencyInjection;

namespace PokeNotebook
{
    public partial class App : Application
    {
        private readonly IServiceProvider _services;

        public App(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(_services.GetRequiredService<AppShell>());
#if WINDOWS
            window.Width = 430;
            window.Height = 900;
#endif
            return window;
        }
    }
}
