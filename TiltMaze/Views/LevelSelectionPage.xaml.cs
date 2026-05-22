using TiltMaze.Helpers;

namespace TiltMaze.Views;

public partial class LevelSelectionPage : ContentPage
{
    private int _selectedLevel = 1;

    public LevelSelectionPage()
    {
        InitializeComponent();
        ApplyUnlockState();
        WireLevelCards();
    }

    private void ApplyUnlockState()
    {
        bool level2Unlocked = GameSettings.UnlockedLevel >= 2;
        bool level3Unlocked = GameSettings.UnlockedLevel >= 3;

        Level2Card.Opacity = level2Unlocked ? 1 : 0.5;
        Level3Card.Opacity = level3Unlocked ? 1 : 0.5;
    }

    private void WireLevelCards()
    {
        var tap1 = new TapGestureRecognizer();
        tap1.Tapped += (_, _) => SelectLevel(1);
        Level1Card.GestureRecognizers.Add(tap1);

        var tap2 = new TapGestureRecognizer();
        tap2.Tapped += (_, _) =>
        {
            if (GameSettings.UnlockedLevel >= 2)
                SelectLevel(2);
        };
        Level2Card.GestureRecognizers.Add(tap2);

        var tap3 = new TapGestureRecognizer();
        tap3.Tapped += (_, _) =>
        {
            if (GameSettings.UnlockedLevel >= 3)
                SelectLevel(3);
        };
        Level3Card.GestureRecognizers.Add(tap3);
    }

    private void SelectLevel(int level)
    {
        _selectedLevel = level;
        HighlightCard(Level1Card, level == 1);
        HighlightCard(Level2Card, level == 2);
        HighlightCard(Level3Card, level == 3);
    }

    private static void HighlightCard(Border card, bool active)
    {
        card.Stroke = active
            ? Color.FromArgb("#00D2FF")
            : Color.FromArgb("#3347D6FF");
        card.StrokeThickness = active ? 2 : 1;
        card.BackgroundColor = Color.FromArgb("#661C1F29");
    }

    private async void PlayFabButton_Clicked(object sender, EventArgs e)
        => await NavigationHelper.PushGameAsync(_selectedLevel);

    private async void BackButton_Clicked(object sender, EventArgs e)
        => await NavigationHelper.PopAsync();

    private async void OpenSettings_Clicked(object sender, EventArgs e)
        => await NavigationHelper.PushSettingsAsync();
}
