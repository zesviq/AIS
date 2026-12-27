using AIS.Core;
using AIS.Core.Contracts;
using AIS.DataAccessLayer;
using AIS.Presenter;
using AIS.Shared;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace AIS.Wpf;

/// <summary>Composition Root: единственное место сборки приложения и DI.</summary>
public partial class App : Application
{
    private ServiceProvider? _services;
    private Presenter? _presenter;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        services.AddSingleton<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<BusinessLogic>();
        services.AddSingleton<IApplicationModel, ApplicationModel>();
        services.AddSingleton<MainWindow>();
        services.AddSingleton<IView>(provider => provider.GetRequiredService<MainWindow>());
        services.AddSingleton<Presenter>();

        _services = services.BuildServiceProvider(validateScopes: true);

        var window = _services.GetRequiredService<MainWindow>();
        _presenter = _services.GetRequiredService<Presenter>();
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _presenter?.Dispose();
        _services?.Dispose();
        base.OnExit(e);
    }
}
