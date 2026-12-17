using System;
using System.Collections.Generic;
using System.Linq;

namespace NewLoopPlus.Core;

/// <summary>Which restart abilities the game's ability lists show, with the talents file's talents in them.</summary>
public static class AbilityRules
{
    /// <summary>
    /// New Loop Plus talents the game now has a copy of, and that copy. Hardened Defenses (5123) gives the same
    /// effect as the game's Fortified (2019, added in 1.2.24311).
    /// </summary>
    public static readonly IReadOnlyDictionary<int, int> GivesWayTo = new Dictionary<int, int> { [5123] = 2019 };

    /// <summary>
    /// Under autumn rules the game lists only the abilities autumn had and hides the rest. A talent the game's table
    /// never had comes from the talents file, which autumn saves had too, so it stays listed. Until the game's talents
    /// are known, the game's answer stands.
    /// </summary>
    public static bool IsHidden(int talentId, bool gameHides, IReadOnlySet<int>? gameTalents) =>
        gameHides && (gameTalents == null || gameTalents.Contains(talentId));

    /// <summary>
    /// The talents to take out of a list: each New Loop Plus talent listed next to the game's copy of it. One the player
    /// already owns a level of stays, so nothing bought goes missing.
    /// </summary>
    public static List<int> Duplicates(Func<int, bool> isListed, Func<int, int> ownedLevel) =>
        GivesWayTo.Where(pair => isListed(pair.Key) && isListed(pair.Value) && ownedLevel(pair.Key) <= 0).Select(pair => pair.Key).ToList();
}
