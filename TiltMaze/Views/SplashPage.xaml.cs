using TiltMaze.Helpers;

namespace TiltMaze.Views;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        StatusBarHelper.ApplyTransparent();
        await AnimateLoadingAsync();
        if (Application.Current is not null)
            Application.Current.MainPage = new AppShell();
    }

    private async Task AnimateLoadingAsync()
    {
        for (int i = 0; i <= 100; i++)
        {
            double progress = i / 100.0;
            LoadingBar.Progress = progress;
            LoadingPercentLabel.Text = i >= 100 ? "READY" : $"{i}%";
            if (i >= 100)
            {
                LoadingPercentLabel.TextColor = Color.FromArgb("#EBB2FF");
            }

            int delay = i > 80 ? 25 : 12;
            await Task.Delay(delay);
        }

        await Task.Delay(400);
    }
}
