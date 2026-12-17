using System.Collections.Generic;
using NewLoopPlus.Core;
using Xunit;

namespace NewLoopPlus.Tests;

/// <summary>
/// Since 1.2.24311 a save under autumn rules lists only the restart abilities autumn had, and the game added Fortified,
/// the same reward as Hardened Defenses.
/// </summary>
public class AbilityListTests
{
    private static readonly HashSet<int> GameTalents = new() { 1001, 2018, 2019 };

    [Fact]
    public void Under_autumn_rules_a_reward_from_the_talents_file_stays_listed()
    {
        Assert.False(AbilityRules.IsHidden(5101, gameHides: true, GameTalents));
        Assert.False(AbilityRules.IsHidden(5123, gameHides: true, GameTalents));
    }

    [Fact]
    public void Under_autumn_rules_a_game_ability_autumn_did_not_have_stays_hidden()
    {
        Assert.True(AbilityRules.IsHidden(2019, gameHides: true, GameTalents));
    }

    [Fact]
    public void The_mod_never_hides_an_ability_the_game_lists()
    {
        Assert.False(AbilityRules.IsHidden(2019, gameHides: false, GameTalents));
        Assert.False(AbilityRules.IsHidden(5101, gameHides: false, GameTalents));
    }

    [Fact]
    public void Before_the_game_talents_are_known_the_game_answer_stands()
    {
        Assert.True(AbilityRules.IsHidden(5101, gameHides: true, null));
    }

    [Fact]
    public void Hardened_Defenses_leaves_a_list_that_has_Fortified()
    {
        var listed = new HashSet<int> { 2018, 2019, 5123 };

        Assert.Equal(new[] { 5123 }, AbilityRules.Duplicates(listed.Contains, _ => 0));
    }

    [Fact]
    public void Hardened_Defenses_stays_when_the_player_owns_some_of_it()
    {
        var listed = new HashSet<int> { 2019, 5123 };

        Assert.Empty(AbilityRules.Duplicates(listed.Contains, id => id == 5123 ? 2 : 0));
    }

    [Fact]
    public void Hardened_Defenses_stays_where_Fortified_is_not_listed()
    {
        var listed = new HashSet<int> { 2018, 5123 };

        Assert.Empty(AbilityRules.Duplicates(listed.Contains, _ => 0));
    }
}
