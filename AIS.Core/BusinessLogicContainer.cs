using AIS.Core.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace AIS.Core;

/// <summary>
/// Создаёт и хранит DI-контейнер бизнес-слоя.
/// Регистрация конкретной реализации Unit of Work выполняется на уровне приложения.
/// </summary>
public static class BusinessLogicContainer
{
    private static ServiceProvider? _serviceProvider;

    /// <summary>
    /// Создаёт контейнер и регистрирует BusinessLogic и его зависимости как Singleton.
    /// </summary>
    /// <param name="config">Регистрация реализаций абстракций инфраструктурного слоя.</param>
    public static void Build(Action<IServiceCollection> config)
    {
        ArgumentNullException.ThrowIfNull(config);

        if (_serviceProvider is not null)
            throw new InvalidOperationException("DI-контейнер уже создан.");

        var services = new ServiceCollection();
        config(services);
        services.AddSingleton<BusinessLogic>();

        _serviceProvider = services.BuildServiceProvider(validateScopes: true);
    }

    /// <summary>Возвращает зарегистрированный объект бизнес-логики.</summary>
    public static T GetRequiredService<T>() where T : notnull
    {
        if (_serviceProvider is null)
            throw new InvalidOperationException("DI-контенер не создан. Дайте..");

        return _serviceProvider.GetRequiredService<T>();
    }

    /// <summary>Освобождает Singleton-объекты и закрывает контейнер.</summary>
    public static void Dispose()
    {
        _serviceProvider?.Dispose();
        _serviceProvider = null;
    }
}
