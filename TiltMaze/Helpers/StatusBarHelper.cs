namespace TiltMaze.Helpers;

public static class StatusBarHelper
{
    public static void ApplyTransparent()
    {
#if ANDROID
        var activity = Platform.CurrentActivity;
        if (activity?.Window is null)
            return;

        activity.Window.SetStatusBarColor(Android.Graphics.Color.Transparent);
#endif
    }
}
