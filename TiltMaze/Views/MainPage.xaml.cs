namespace TiltMaze.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void StartButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GamePage());
    }

    private async void LevelButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LevelSelectionPage());
    }

    private void ExitButton_Clicked(object sender, EventArgs e)
    {
        Application.Current.Quit();
    }
}