using DeckPanel.Core.Config;
using DeckPanel.Core.Protocol;
using DeckPanel.Core.State;

namespace DeckPanel.Tests;

public class AgentStateTests
{
    private static AgentState NewState()
    {
        var path = Path.Combine(Path.GetTempPath(), "deckpanel-tests", Guid.NewGuid().ToString("N"), "config.json");
        var store = new ConfigStore(path);
        return new AgentState(store, store.LoadOrCreate(), "0.0.1");
    }

    [Fact]
    public void SetPage_switches_and_raises_changed()
    {
        var state = NewState();
        StateMessage? seen = null;
        state.Changed += s => seen = s;
        var target = state.ActiveProfile.Pages[1].Id;

        Assert.True(state.SetPage(target));

        Assert.Equal(target, state.ActivePage.Id);
        Assert.NotNull(seen);
        Assert.Equal(target, seen!.ActivePageId);
    }

    [Fact]
    public void SetPage_unknown_id_returns_false()
    {
        var state = NewState();
        Assert.False(state.SetPage("missing"));
    }

    [Fact]
    public void Snapshot_serializes_with_type_and_camel_case()
    {
        var state = NewState();
        var json = ProtocolJson.Serialize(state.Snapshot());

        Assert.Contains("\"type\":\"snapshot\"", json);
        Assert.Contains("\"activePageId\"", json);
        Assert.DoesNotContain("tokenHash", json);
    }
}
