using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using SHHSPostClient.ViewModels;
using SHHSPostClient.Views;
using System;
using Microsoft.Extensions.DependencyInjection;
using SHHSPostClient.Services;

namespace SHHSPostClient;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;//容器
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted()
    {
        //依赖注入
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton<ShhsPostApiService>();

        Services = serviceCollection.BuildServiceProvider();




        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel()
            };
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
        {
            singleViewFactoryApplicationLifetime.MainViewFactory = () => new MainView { DataContext = new MainViewModel() };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = new MainViewModel()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}