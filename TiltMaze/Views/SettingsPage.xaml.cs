using TiltMaze.Helpers;

namespace TiltMaze.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        LoadSettings();
    }

    private void LoadSettings()
    {
        VolumeSlider.Value = GameSettings.MasterVolume;
        VolumeLabel.Text = $"{(int)GameSettings.MasterVolume}%";
        MusicSwitch.IsToggled = GameSettings.MusicEnabled;
        HapticSwitch.IsToggled = GameSettings.HapticEnabled;
        UpdateDifficultyButtons(GameSettings.Difficulty);
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        SaveSettings();
        await NavigationHelper.PopAsync();
    }

    private void VolumeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        VolumeLabel.Text = $"{(int)e.NewValue}%";
    }

    private void DifficultyButton_Clicked(object sender, EventArgs e)
    {
        if (sender == CadetButton)
            UpdateDifficultyButtons("Cadet");
        else if (sender == EliteButton)
            UpdateDifficultyButtons("Elite");
        else
            UpdateDifficultyButtons("Pilot");
    }

    private void UpdateDifficultyButtons(string difficulty)
    {
        CadetButton.BackgroundColor = Colors.Transparent;
        PilotButton.BackgroundColor = Colors.Transparent;
        EliteButton.BackgroundColor = Colors.Transparent;
        CadetButton.TextColor = Color.FromArgb("#BBC9CF");
        PilotButton.TextColor = Color.FromArgb("#BBC9CF");
        EliteButton.TextColor = Color.FromArgb("#BBC9CF");

        Button active = difficulty switch
        {
            "Cadet" => CadetButton,
            "Elite" => EliteButton,
            _ => PilotButton
        };

        active.BackgroundColor = Color.FromArgb("#00D2FF");
        active.TextColor = Color.FromArgb("#003543");
        GameSettings.Difficulty = difficulty;
    }

    private async void ResetButton_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Reset Data",
            "Clear all progress and settings?",
            "Reset",
            "Cancel");

        if (confirm)
        {
            GameSettings.ResetAll();
            LoadSettings();
        }
    }

    private void SaveSettings()
    {
        GameSettings.MasterVolume = VolumeSlider.Value;
        GameSettings.MusicEnabled = MusicSwitch.IsToggled;
        GameSettings.HapticEnabled = HapticSwitch.IsToggled;
        GameSettings.Save();
    }

    protected override void OnDisappearing()
    {
        SaveSettings();
        base.OnDisappearing();
    }
}
