using TiltMaze.Helpers;

namespace TiltMaze;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Loaded += (_, _) => StatusBarHelper.ApplyTransparent();
    }
}