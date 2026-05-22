using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AColor = Android.Graphics.Color;

namespace TiltMaze;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize
        | ConfigChanges.Orientation
        | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize
        | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        SetTransparentStatusBar();
    }

    private void SetTransparentStatusBar()
    {
        if (Window is null || Build.VERSION.SdkInt < BuildVersionCodes.Lollipop)
            return;

        Window.SetStatusBarColor(AColor.Transparent);
        Window.SetNavigationBarColor(AColor.ParseColor("#0A0E17")!);

        if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
        {
            Window.SetDecorFitsSystemWindows(false);
        }

#pragma warning disable CS0618, CA1422
        Window.DecorView.SystemUiVisibility = (StatusBarVisibility)(
            SystemUiFlags.LayoutStable | SystemUiFlags.LayoutFullscreen);
#pragma warning restore CS0618, CA1422
    }
}
