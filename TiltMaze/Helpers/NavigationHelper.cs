namespace TiltMaze.Helpers;

/// <summary>
/// Shell stack navigation only — do not use Routing.RegisterRoute for these pages.
/// </summary>
public static class NavigationHelper
{
    private static int _pushDepth;

    public static async Task PushGameAsync(int level)
    {
        if (!await TryBeginPushAsync())
            return;

        try
        {
            await GetNavigator().PushAsync(new Views.GamePage(level));
        }
        finally
        {
            EndPush();
        }
    }

    public static async Task PushLevelsAsync()
    {
        if (!await TryBeginPushAsync())
            return;

        try
        {
            await GetNavigator().PushAsync(new Views.LevelSelectionPage());
        }
        finally
        {
            EndPush();
        }
    }

    public static async Task PushSettingsAsync()
    {
        if (!await TryBeginPushAsync())
            return;

        try
        {
            await GetNavigator().PushAsync(new Views.SettingsPage());
        }
        finally
        {
            EndPush();
        }
    }

    public static async Task PushResultAsync(int level, int seconds, int stars)
    {
        if (!await TryBeginPushAsync())
            return;

        try
        {
            await GetNavigator().PushAsync(new Views.ResultPage(level, seconds, stars));
        }
        finally
        {
            EndPush();
        }
    }

    /// <summary>Pop result and game, then start a fresh game.</summary>
    public static async Task RetryGameAsync(int level)
    {
        var nav = GetNavigator();
        if (nav.NavigationStack.Count >= 2)
            await nav.PopAsync();
        if (nav.NavigationStack.Count >= 2)
            await nav.PopAsync();

        await PushGameAsync(level);
    }

    public static Task PopAsync() => GetNavigator().PopAsync();

    public static Task PopToRootAsync() => GetNavigator().PopToRootAsync();

    private static INavigation GetNavigator()
    {
        if (Shell.Current?.Navigation is INavigation shellNav)
            return shellNav;

        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page?.Navigation is INavigation nav)
            return nav;

        throw new InvalidOperationException("No navigation stack is available.");
    }

    private static Task<bool> TryBeginPushAsync()
    {
        if (Interlocked.CompareExchange(ref _pushDepth, 1, 0) != 0)
            return Task.FromResult(false);

        return Task.FromResult(true);
    }

    private static void EndPush() => Interlocked.Exchange(ref _pushDepth, 0);
}
