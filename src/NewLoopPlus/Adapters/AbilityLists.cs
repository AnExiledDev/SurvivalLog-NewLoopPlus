using System;
using System.Collections.Generic;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using NewLoopPlus.Core;
using Il2CppTalents = Il2CppSystem.Collections.Generic.Dictionary<int, Il2CppSystem.Collections.Generic.Dictionary<int, GameCore.HotUpdate.Config_Talent>>;

namespace NewLoopPlus.Adapters;

/// <summary>
/// The restart ability lists. Since 1.2.24311 a save under autumn rules lists only the abilities autumn had
/// (GameKey.IsAbilityHiddenUnderAutumnRules, asked by ConfigManager.GetTalentsByShowType), which would hide every
/// talent the talents file adds; the first hook keeps those listed. The second takes Hardened Defenses out of a list
/// that also has the game's Fortified, the same reward, unless the player owns some of it. Under autumn rules the game
/// hides Fortified, so Hardened Defenses is listed there. Static because Harmony hooks have nowhere else to look.
/// </summary>
internal static class AbilityLists
{
    private static PatchKit? _hooks;
    private static IReadOnlySet<int>? _gameTalents;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;
        hooks.Patch(typeof(AbilityLists), typeof(GameKey), nameof(GameKey.IsAbilityHiddenUnderAutumnRules), new[] { typeof(int) }, postfix: nameof(AfterHiddenCheck),
            consequence: "in saves under autumn rules the talents the talents file adds are not listed");
        hooks.Patch(typeof(AbilityLists), typeof(ConfigManager), nameof(ConfigManager.GetTalentsByShowType), new[] { typeof(int), typeof(bool) }, postfix: nameof(AfterList),
            consequence: "Hardened Defenses is listed next to the game's Fortified");
    }

    /// <summary>The talent IDs in the game's table, before the talents file adds any. Set by TalentTables.</summary>
    public static void UseGameTalents(IEnumerable<int> ids) => _gameTalents = new HashSet<int>(ids);

    private static void AfterHiddenCheck(int __0, ref bool __result)
    {
        try
        {
            __result = AbilityRules.IsHidden(__0, __result, _gameTalents);
        }
        catch (Exception ex)
        {
            _hooks?.Fail("listing the talents file's abilities under autumn rules", ex);
        }
    }

    private static void AfterList(Il2CppTalents __result)
    {
        try
        {
            if (__result == null || __result.Count == 0) return;

            foreach (var id in AbilityRules.Duplicates(__result.ContainsKey, Perks.Level)) __result.Remove(id);
        }
        catch (Exception ex)
        {
            _hooks?.Fail("taking Hardened Defenses out of the list next to Fortified", ex);
        }
    }
}
