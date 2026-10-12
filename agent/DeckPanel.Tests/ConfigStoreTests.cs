using DeckPanel.Core.Config;
using DeckPanel.Core.Models;

namespace DeckPanel.Tests;

public class ConfigStoreTests
{
    [Fact]
    public void Default_config_has_one_profile_with_two_pages_of_four_slots()
    {
        var cfg = ConfigStore.CreateDefault();

        var profile = Assert.Single(cfg.Profiles);
        Assert.Equal(profile.Id, cfg.ActiveProfileId);
        Assert.Equal(2, profile.Pages.Count);
        Assert.Equal(profile.Pages[0].Id, profile.ActivePageId);
        Assert.All(profile.Pages, p =>
        {
            Assert.Equal(4, p.Tracks.Count);
            Assert.Equal(4, p.Actions.Count);
        });
        Assert.Equal(Channels.Game, profile.Pages[0].Tracks[0].Channel);
    }

    [Fact]
    public void Save_then_load_roundtrips()
    {
        var path = Path.Combine(Path.GetTempPath(), "deckpanel-tests", Guid.NewGuid().ToString("N"), "config.json");
        var store = new ConfigStore(path);
        try
        {
            var created = store.LoadOrCreate();
            Assert.True(File.Exists(path));

            created.AgentName = "TestPC";
            created.Profiles[0].Pages[0].Tracks[1].Name = "Discord";
            store.Save(created);

            var loaded = new ConfigStore(path).LoadOrCreate();
            Assert.Equal("TestPC", loaded.AgentName);
            Assert.Equal("Discord", loaded.Profiles[0].Pages[0].Tracks[1].Name);
            Assert.Equal(created.ActiveProfileId, loaded.ActiveProfileId);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
        }
    }

    [Fact]
    public void Normalize_repairs_broken_active_ids()
    {
        var cfg = ConfigStore.CreateDefault();
        cfg.ActiveProfileId = "nope";
        cfg.Profiles[0].ActivePageId = "nope";

        ConfigStore.Normalize(cfg);

        Assert.Equal(cfg.Profiles[0].Id, cfg.ActiveProfileId);
        Assert.Equal(cfg.Profiles[0].Pages[0].Id, cfg.Profiles[0].ActivePageId);
    }
}
