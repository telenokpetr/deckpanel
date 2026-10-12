namespace DeckPanel.Core.Providers;

/// <summary>
/// Точка расширения агента. Провайдеры появятся на следующих этапах:
/// аудио (этап 1), метрики (этап 2), мониторы (этап 3), действия и плагины (этап 4).
/// Каждый провайдер поднимается при старте агента и останавливается при выходе.
/// </summary>
public interface IProvider
{
    string Name { get; }
    Task StartAsync(CancellationToken ct);
    Task StopAsync(CancellationToken ct);
}
