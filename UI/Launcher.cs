using Avalonia;

namespace UI;

// https://github.com/AvaloniaUI/Avalonia.Templates/tree/main/templates/csharp/app-mvvm
sealed class Launcher
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);
    
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<MainApp>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
