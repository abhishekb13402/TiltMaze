using TiltMaze.Helpers;

namespace TiltMaze.Views;

public partial class ResultPage : ContentPage
{
    private readonly int _level;
    private readonly int _seconds;
    private readonly int _stars;

    public ResultPage(int level, int seconds, int stars)
    {
        InitializeComponent();
        _level = level;
        _seconds = seconds;
        _stars = stars;
        BindResults();
    }

    private void BindResults()
    {
        HeaderLevelLabel.Text = $"LEVEL {_level:D2}";
        string formatted = FormatTime(_seconds);
        HeaderTimeLabel.Text = formatted;
        TimeResultLabel.Text = formatted;
        StarsLabel.Text = $"STARS EARNED: {_stars}/3";

        Star1.Text = _stars >= 1 ? "★" : "☆";
        Star2.Text = _stars >= 2 ? "★" : "☆";
        Star3.Text = _stars >= 3 ? "★" : "☆";

        Star1.TextColor = _stars >= 1 ? Color.FromArgb("#00F7E8") : Color.FromArgb("#859399");
        Star2.TextColor = _stars >= 2 ? Color.FromArgb("#00F7E8") : Color.FromArgb("#859399");
        Star3.TextColor = _stars >= 3 ? Color.FromArgb("#00F7E8") : Color.FromArgb("#859399");
    }

    private static string FormatTime(int totalSeconds)
    {
        int mins = totalSeconds / 60;
        int secs = totalSeconds % 60;
        return $"{mins:D2}:{secs:D2}";
    }

    private async void ContinueButton_Clicked(object sender, EventArgs e)
    {
        if (_level < 3 && GameSettings.UnlockedLevel <= _level)
        {
            GameSettings.UnlockedLevel = _level + 1;
            GameSettings.Save();
        }

        await NavigationHelper.PopToRootAsync();
    }

    private async void RetryButton_Clicked(object sender, EventArgs e)
        => await NavigationHelper.RetryGameAsync(_level);
}
