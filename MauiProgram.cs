using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using PokeNotebook.Services;
using PokeNotebook.ViewModels;
using PokeNotebook.Views;

namespace PokeNotebook
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("pokemon_pixel_font.ttf", "PokemonPixel");
                });

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<PokeApiService>();
            builder.Services.AddSingleton<BulbagardenService>();
            builder.Services.AddTransient<EggPlannerViewModel>();
            builder.Services.AddTransient<LoreNotebookViewModel>();
            builder.Services.AddTransient<EggPlannerPage>();
            builder.Services.AddTransient<LoreNotebookPage>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<AppShell>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
