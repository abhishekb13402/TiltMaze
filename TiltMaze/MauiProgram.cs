using Microsoft.Extensions.Logging;
using TiltMaze.Services;
using TiltMaze.ViewModels;
using TiltMaze.Views;

namespace TiltMaze
{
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

            // Pages
            builder.Services.AddTransient<SplashPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<GamePage>();
            builder.Services.AddTransient<ResultPage>();
            builder.Services.AddTransient<LevelSelectionPage>();
            builder.Services.AddTransient<SettingsPage>();

            // ViewModels
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<GameViewModel>();

            // Services
            builder.Services.AddSingleton<GameEngineService>();
            builder.Services.AddSingleton<SensorService>();
            builder.Services.AddSingleton<AudioService>();
            builder.Services.AddSingleton<StorageService>();
            builder.Services.AddSingleton<CollisionService>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
