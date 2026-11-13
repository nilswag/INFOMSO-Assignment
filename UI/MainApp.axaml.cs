using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using UI.services;
using UI.viewmodels;
using UI.views;

namespace UI;

// https://github.com/AvaloniaUI/Avalonia.Templates/tree/main/templates/csharp/app-mvvm
// https://github.com/AvaloniaUI/AvaloniaUI.QuickGuides/tree/main/IoCFileOps
public partial class MainApp : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(),
            };

            var services = new ServiceCollection();
            services.AddSingleton<IFilesService>(_ => new FilesService(desktop.MainWindow));
            Services = services.BuildServiceProvider();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public new static MainApp? Current => Application.Current as MainApp;

    public IServiceProvider? Services { get; private set; }
}
