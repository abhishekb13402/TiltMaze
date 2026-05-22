using TiltMaze.Helpers;

namespace TiltMaze.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void StartButton_Tapped(object? sender, EventArgs e)
        => await NavigationHelper.PushGameAsync(1);

    private async void LevelButton_Tapped(object? sender, EventArgs e)
        => await NavigationHelper.PushLevelsAsync();

    private async void SettingsButton_Tapped(object? sender, EventArgs e)
        => await NavigationHelper.PushSettingsAsync();

}
