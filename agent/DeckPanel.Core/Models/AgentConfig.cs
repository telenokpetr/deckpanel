namespace DeckPanel.Core.Models;

/// <summary>Корневой конфиг агента. Хранится в %AppData%\DeckPanel\config.json.</summary>
public sealed class AgentConfig
{
    public int Version { get; set; } = 1;
    public string AgentName { get; set; } = Environment.MachineName;
    public int Port { get; set; } = 4780;
    public int DiscoveryPort { get; set; } = 4781;
    public string ActiveProfileId { get; set; } = "";
    public List<Profile> Profiles { get; set; } = new();
    public List<PairedDevice> PairedDevices { get; set; } = new();
}

/// <summary>Профиль: набор страниц и назначений (до 12 штук, как в Stream Control).</summary>
public sealed class Profile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Профиль";
    public string ActivePageId { get; set; } = "";
    public List<Page> Pages { get; set; } = new();
}

/// <summary>Страница: N слотов треков и N слотов действий.</summary>
public sealed class Page
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Страница";
    public List<TrackSlot> Tracks { get; set; } = new();
    public List<ActionSlot> Actions { get; set; } = new();
}

/// <summary>Слот трека: один "энкодер". Привязан к каналу.</summary>
public sealed class TrackSlot
{
    public int Index { get; set; }
    /// <summary>Идентификатор канала из <see cref="Channels"/> или null, если слот пуст.</summary>
    public string? Channel { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    /// <summary>Цвет VU-метра в формате #RRGGBB. Пустая строка = цвет темы.</summary>
    public string Color { get; set; } = "";
}

/// <summary>Слот действия: одна кнопка.</summary>
public sealed class ActionSlot
{
    public int Index { get; set; }
    /// <summary>Тип действия (например "hotkey", "launch", "mute") или null, если слот пуст.</summary>
    public string? ActionType { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public Dictionary<string, string> Params { get; set; } = new();
}

/// <summary>Сопряжённая панель (планшет, браузер). Храним только хэш токена.</summary>
public sealed class PairedDevice
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string TokenHash { get; set; } = "";
    public DateTimeOffset PairedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset LastSeen { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>Фиксированный набор каналов по образцу Stream 200 XLR. Список расширяемый.</summary>
public static class Channels
{
    public const string Game = "game";
    public const string Chat = "chat";
    public const string Music = "music";
    public const string System = "system";
    public const string Aux = "aux";
    public const string Microphone = "mic";
    public const string LineIn = "linein";

    public static readonly IReadOnlyList<ChannelInfo> All = new[]
    {
        new ChannelInfo(Game, "Game", ChannelKind.Playback),
        new ChannelInfo(Chat, "Chat", ChannelKind.Playback),
        new ChannelInfo(Music, "Music", ChannelKind.Playback),
        new ChannelInfo(System, "System", ChannelKind.Playback),
        new ChannelInfo(Aux, "Aux", ChannelKind.Playback),
        new ChannelInfo(Microphone, "Microphone", ChannelKind.Input),
        new ChannelInfo(LineIn, "Line In", ChannelKind.Input),
    };
}

public enum ChannelKind { Playback, Input }

public sealed record ChannelInfo(string Id, string Name, ChannelKind Kind);
