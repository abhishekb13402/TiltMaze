using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Layouts;
using TiltMaze.Helpers;
using TiltMaze.Models;
using TiltMaze.Services;

namespace TiltMaze.Views;

public partial class GamePage : ContentPage
{
    private readonly SensorService _sensorService;
    private readonly GameEngineService _gameEngineService;
    private readonly CollisionService _collisionService;
    private readonly int _level;

    private IDispatcherTimer? _timer;
    private int _secondsElapsed;
    private bool _levelCompleted;
    private bool _isPaused;

    public GamePage(int level = 1)
    {
        InitializeComponent();

        _level = level;
        LevelLabel.Text = level.ToString("D2");

        _sensorService = new SensorService();
        _gameEngineService = new GameEngineService();
        _collisionService = new CollisionService();

        _gameEngineService.Player.Speed *= GameSettings.SpeedMultiplier;

        InitializeGame();
    }

    private void InitializeGame()
    {
        _levelCompleted = false;
        _secondsElapsed = 0;
        ScoreLabel.Text = "0";
        TimerLabel.Text = "00:00:00";

        GameSurface.Children.Clear();

        _gameEngineService.InitializeMaze();
        DrawMazeWalls();

        GameSurface.Children.Add(PlayerBall);
        GameSurface.Children.Add(GoalBox);

        AbsoluteLayout.SetLayoutBounds(GoalBox, new Rect(
            _gameEngineService.Goal.X,
            _gameEngineService.Goal.Y,
            _gameEngineService.Goal.Width,
            _gameEngineService.Goal.Height));

        UpdatePlayerPosition();
    }

    private void PauseButton_Clicked(object sender, EventArgs e)
    {
        if (_levelCompleted)
            return;

        _isPaused = true;
        _sensorService.Stop();
        _timer?.Stop();
        PauseOverlay.IsVisible = true;
    }

    private void ResumeButton_Clicked(object sender, EventArgs e)
    {
        PauseOverlay.IsVisible = false;
        _isPaused = false;
        _sensorService.Start();
        _timer?.Start();
    }

    private void RestartButton_Clicked(object sender, EventArgs e)
    {
        PauseOverlay.IsVisible = false;
        _isPaused = false;
        InitializeGame();
        _sensorService.Start();
        StartTimer();
    }

    private async void ExitMenuButton_Clicked(object sender, EventArgs e)
    {
        _sensorService.Stop();
        _timer?.Stop();
        await NavigationHelper.PopToRootAsync();
    }

    private void StartTimer()
    {
        _timer?.Stop();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) =>
        {
            if (_isPaused || _levelCompleted)
                return;

            _secondsElapsed++;
            TimerLabel.Text = FormatElapsed(_secondsElapsed);
            ScoreLabel.Text = (_secondsElapsed * 10).ToString("N0");
        };
        _timer.Start();
    }

    private static string FormatElapsed(int totalSeconds)
    {
        int hours = totalSeconds / 3600;
        int mins = (totalSeconds % 3600) / 60;
        int secs = totalSeconds % 60;
        return $"{hours:D2}:{mins:D2}:{secs:D2}";
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _sensorService.OnSensorChanged += SensorChanged;
        _sensorService.Start();
        StartTimer();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _sensorService.Stop();
        _sensorService.OnSensorChanged -= SensorChanged;
        _timer?.Stop();
    }

    private void SensorChanged(double x, double y)
    {
        if (_isPaused || _levelCompleted)
            return;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            double moveX = -x * _gameEngineService.Player.Speed;
            double moveY = y * _gameEngineService.Player.Speed;

            double oldX = _gameEngineService.Player.X;
            _gameEngineService.Player.X += moveX;

            if (CollidesWithAnyWall())
                _gameEngineService.Player.X = oldX;

            double oldY = _gameEngineService.Player.Y;
            _gameEngineService.Player.Y += moveY;

            if (CollidesWithAnyWall())
                _gameEngineService.Player.Y = oldY;

            if (_gameEngineService.Player.X < 20)
                _gameEngineService.Player.X = 20;
            if (_gameEngineService.Player.Y < 20)
                _gameEngineService.Player.Y = 20;
            if (_gameEngineService.Player.X > 290)
                _gameEngineService.Player.X = 290;
            if (_gameEngineService.Player.Y > 600)
                _gameEngineService.Player.Y = 600;

            if (_collisionService.CheckGoalCollision(
                _gameEngineService.Player.X,
                _gameEngineService.Player.Y,
                _gameEngineService.Player.Size,
                _gameEngineService.Goal))
            {
                CompleteLevel();
            }

            UpdatePlayerPosition();
        });
    }

    private bool CollidesWithAnyWall()
    {
        foreach (var wall in _gameEngineService.Walls)
        {
            if (_collisionService.CheckCollision(
                _gameEngineService.Player.X,
                _gameEngineService.Player.Y,
                _gameEngineService.Player.Size,
                wall))
            {
                return true;
            }
        }

        return false;
    }

    private void CompleteLevel()
    {
        if (_levelCompleted)
            return;

        _levelCompleted = true;
        _sensorService.Stop();
        _timer?.Stop();

        int stars = CalculateStars(_secondsElapsed);
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(300);
            await NavigationHelper.PushResultAsync(_level, _secondsElapsed, stars);
        });
    }

    private static int CalculateStars(int seconds)
    {
        if (seconds <= 45)
            return 3;
        if (seconds <= 90)
            return 2;
        return 1;
    }

    private void UpdatePlayerPosition()
    {
        AbsoluteLayout.SetLayoutBounds(
            PlayerBall,
            new Rect(
                _gameEngineService.Player.X,
                _gameEngineService.Player.Y,
                _gameEngineService.Player.Size,
                _gameEngineService.Player.Size));
    }

    private void DrawMazeWalls()
    {
        foreach (MazeWall wall in _gameEngineService.Walls)
        {
            var wallView = new BoxView
            {
                BackgroundColor = Color.FromArgb("#47D6FF"),
                CornerRadius = Math.Min(wall.Width, wall.Height) / 2
            };

            wallView.Shadow = new Shadow
            {
                Brush = Color.FromArgb("#47D6FF"),
                Radius = 8,
                Opacity = 0.5f
            };

            AbsoluteLayout.SetLayoutBounds(
                wallView,
                new Rect(wall.X, wall.Y, wall.Width, wall.Height));

            AbsoluteLayout.SetLayoutFlags(wallView, AbsoluteLayoutFlags.None);
            GameSurface.Children.Add(wallView);
        }
    }
}
