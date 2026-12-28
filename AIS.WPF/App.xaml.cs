using AIS.Core;
using AIS.Core.Contracts;
using AIS.DataAccessLayer;
using AIS.Presenter;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace AIS.Wpf;

/// <summary>Composition Root: регистрация зависимостей и запуск корневой ViewModel.</summary>
public partial class App : Application
{
    private ServiceProvider? _services;
    private ViewModelManager? _viewModels;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        services.AddSingleton<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<BusinessLogic>();
        services.AddSingleton<IApplicationModel, ApplicationModel>();
        services.AddSingleton<IViewManager, ViewManager>();
        services.AddSingleton<ViewModelManager>();

        _services = services.BuildServiceProvider(validateScopes: true);
        _viewModels = _services.GetRequiredService<ViewModelManager>();
        _viewModels.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _viewModels?.Dispose();
        _services?.Dispose();
        base.OnExit(e);
    }
}
