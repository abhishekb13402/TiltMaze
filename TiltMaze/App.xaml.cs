using TiltMaze.Views;

namespace TiltMaze;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        Helpers.GameSettings.Load();
        MainPage = new SplashPage();
    }
}
