using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Layouts;
using TiltMaze.Models;
using TiltMaze.Services;

namespace TiltMaze.Views;

public partial class GamePage : ContentPage
{
    private readonly SensorService _sensorService;

    private readonly GameEngineService _gameEngineService;

    private readonly CollisionService _collisionService;

    private IDispatcherTimer? _timer;

    private int _secondsElapsed = 0;

    private bool _levelCompleted = false;
    public GamePage()
    {
        InitializeComponent();

        _sensorService = new SensorService();

        _gameEngineService = new GameEngineService();

        _collisionService = new CollisionService();

        _gameEngineService.InitializeMaze();

        DrawMazeWalls();

        AbsoluteLayout.SetLayoutBounds(GoalBox, new Rect(
            _gameEngineService.Goal.X,
            _gameEngineService.Goal.Y,
            _gameEngineService.Goal.Width,
            _gameEngineService.Goal.Height));

        UpdatePlayerPosition();

        StartTimer();
    }

    private async void PauseButton_Clicked(object sender, EventArgs e)
    {
        _sensorService.Stop();

        _timer?.Stop();

        bool resume = await DisplayAlert(
            "Game Paused",
            "Resume the game?",
            "Resume",
            "Exit");

        if (resume)
        {
            _sensorService.Start();

            _timer?.Start();
        }
        else
        {
            await Navigation.PopAsync();
        }
    }

    private void StartTimer()
    {
        _timer = Dispatcher.CreateTimer();

        _timer.Interval = TimeSpan.FromSeconds(1);

        _timer.Tick += (s, e) =>
        {
            _secondsElapsed++;

            TimerLabel.Text = $"Time: {_secondsElapsed}s";
        };

        _timer.Start();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _sensorService.OnSensorChanged += SensorChanged;

        _sensorService.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _sensorService.Stop();

        _sensorService.OnSensorChanged -= SensorChanged;
    }

    private void SensorChanged(double x, double y)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            double moveX = -x * _gameEngineService.Player.Speed;

            double moveY = y * _gameEngineService.Player.Speed;

            // =========================
            // MOVE X AXIS
            // =========================

            double oldX = _gameEngineService.Player.X;

            _gameEngineService.Player.X += moveX;

            bool collidedX = false;

            foreach (var wall in _gameEngineService.Walls)
            {
                if (_collisionService.CheckCollision(
                    _gameEngineService.Player.X,
                    _gameEngineService.Player.Y,
                    _gameEngineService.Player.Size,
                    wall))
                {
                    collidedX = true;
                    break;
                }
            }

            if (collidedX)
            {
                _gameEngineService.Player.X = oldX;
            }

            // =========================
            // MOVE Y AXIS
            // =========================

            double oldY = _gameEngineService.Player.Y;

            _gameEngineService.Player.Y += moveY;

            bool collidedY = false;

            foreach (var wall in _gameEngineService.Walls)
            {
                if (_collisionService.CheckCollision(
                    _gameEngineService.Player.X,
                    _gameEngineService.Player.Y,
                    _gameEngineService.Player.Size,
                    wall))
                {
                    collidedY = true;
                    break;
                }
            }

            if (collidedY)
            {
                _gameEngineService.Player.Y = oldY;
            }

            // =========================
            // SCREEN BOUNDARIES
            // =========================

            if (_gameEngineService.Player.X < 20)
                _gameEngineService.Player.X = 20;

            if (_gameEngineService.Player.Y < 20)
                _gameEngineService.Player.Y = 20;

            if (_gameEngineService.Player.X > 290)
                _gameEngineService.Player.X = 290;

            if (_gameEngineService.Player.Y > 600)
                _gameEngineService.Player.Y = 600;


            // =========================
            // GOAL DETECTION
            // =========================

            if (!_levelCompleted &&
                _collisionService.CheckGoalCollision(
                    _gameEngineService.Player.X,
                    _gameEngineService.Player.Y,
                    _gameEngineService.Player.Size,
                    _gameEngineService.Goal))
            {
                _levelCompleted = true;
                _sensorService.Stop();
                _timer?.Stop();

                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await Task.Delay(200);

                    ShowLevelComplete();
                });

            }

            // =========================
            // UPDATE UI
            // =========================

            UpdatePlayerPosition();


        });
    }

    private async Task ShowLevelComplete()
    {
        bool nextLevel = await DisplayAlert(
            "Level Complete 🎉",
            $"You completed the maze in {_secondsElapsed} seconds!",
            "Next Level",
            "Replay");

        if (nextLevel)
        {
            await DisplayAlert(
                "Coming Soon 🚀",
                "Level 2 will be added in next phase!",
                "OK");
        }
        else
        {
            await Navigation.PopAsync();
        }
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
            BoxView wallView = new()
            {
                BackgroundColor = Color.FromArgb("#475569")
            };

            AbsoluteLayout.SetLayoutBounds(
                wallView,
                new Rect(
                    wall.X,
                    wall.Y,
                    wall.Width,
                    wall.Height));

            AbsoluteLayout.SetLayoutFlags(
                wallView,
                AbsoluteLayoutFlags.None);

            GameSurface.Children.Add(wallView);
        }
    }
}