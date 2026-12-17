using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using NewLoopPlus.Core;
using Xunit;

namespace NewLoopPlus.Tests;

/// <summary>
/// A talents file keeps the defaults it was written with. When a default changes, an entry the player never touched
/// gets the new one at the next start, still switched on or off as before, and nothing else in the file moves.
/// </summary>
public class TalentFileUpgradeTests
{
    private static readonly string DefaultText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "talents.default.json"));
    private static readonly string PastText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "talents.past.json"));
    private static readonly JsonDocumentOptions Reading = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    [Fact]
    public void An_untouched_old_entry_becomes_the_new_one_and_comments_and_other_entries_stay()
    {
        const string defaults = """
            {
              "talents": [
                { "id": 1, "enabled": false, "levelText": "new" },  // one
                { "id": 2, "enabled": false, "levelText": "same" }
              ]
            }
            """;
        const string past = """{ "talents": [ { "id": 1, "enabled": false, "levelText": "old" } ] }""";
        const string file = """
            {
              // mine
              "talents": [
                { "levelText": "old", "enabled": true, "id": 1 },  // kept
                { "id": 2, "enabled": false, "levelText": "mine" },
                { "id": 3, "levelText": "old" }
              ]
            }
            """;
        const string upgraded = """
            {
              // mine
              "talents": [
                { "id": 1, "enabled": true, "levelText": "new" },  // kept
                { "id": 2, "enabled": false, "levelText": "mine" },
                { "id": 3, "levelText": "old" }
              ]
            }
            """;

        var result = TalentFileUpgrade.Apply(file, defaults, past);

        Assert.Equal(new[] { 1 }, result.Updated);
        Assert.Equal(upgraded, result.Text);
    }

    [Fact]
    public void An_entry_the_player_changed_is_left_alone()
    {
        var entry = PastEntries().First(node => (int)node["id"]! == 1007);

        entry["levels"]![5]!["cost"] = 99;

        var file = "{ \"talents\": [ " + entry.ToJsonString() + " ] }";
        var result = TalentFileUpgrade.Apply(file, DefaultText, PastText);

        Assert.Empty(result.Updated);
        Assert.Same(file, result.Text);
    }

    // The Talents tab saves the file without comments, with "enabled" written in, so that layout must match too.
    [Fact]
    public void Every_old_default_saved_by_the_Talents_tab_becomes_the_current_default_and_stays_switched_on()
    {
        foreach (var entry in PastEntries())
        {
            var id = (int)entry["id"]!;

            entry["enabled"] = true;

            var result = TalentFileUpgrade.Apply("{ \"talents\": [ " + entry.ToJsonString() + " ] }", DefaultText, PastText);
            var talent = Assert.Single(TalentFile.Parse(result.Text).Talents);

            Assert.Equal(new[] { id }, result.Updated);
            Assert.True(talent.Enabled, $"talent {id}");
            Assert.Empty(TalentFileUpgrade.Apply(result.Text, DefaultText, PastText).Updated);
        }
    }

    [Fact]
    public void The_current_default_file_needs_nothing_brought_up_to_date()
    {
        var result = TalentFileUpgrade.Apply(DefaultText, DefaultText, PastText);

        Assert.Empty(result.Updated);
        Assert.Same(DefaultText, result.Text);
    }

    [Fact]
    public void A_file_that_is_not_valid_JSON_is_left_for_the_reader_to_report()
    {
        const string broken = """{ "talents": [ { "id": 1003, """;

        var result = TalentFileUpgrade.Apply(broken, DefaultText, PastText);

        Assert.Empty(result.Updated);
        Assert.Same(broken, result.Text);
    }

    private static JsonObject[] PastEntries() =>
        JsonNode.Parse(PastText, documentOptions: Reading)!["talents"]!.AsArray().Select(node => node!.AsObject().DeepClone().AsObject()).ToArray();
}
