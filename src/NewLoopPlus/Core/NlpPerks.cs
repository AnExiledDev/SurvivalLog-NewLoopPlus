using System;
using System.Collections.Generic;
using System.Linq;

namespace NewLoopPlus.Core;

/// <summary>The effects New Loop Plus carries out itself for whoever owns a talent that gives them ("nlp:name").</summary>
public static class NlpEffect
{
    /// <summary>FloatValue0: the share of the Planning Points kept from the last run paid again as the next loop starts.</summary>
    public const string Interest = "interest";

    /// <summary>IntValue0: the fewest Planning Points a run's end can pay; a run that paid less is topped up as the next loop starts.</summary>
    public const string SafetyNet = "safety-net";

    /// <summary>IntValue0: extra end-of-day rewards to choose from.</summary>
    public const string ExtraPick = "extra-pick";

    /// <summary>FloatValue0: the share more Planning Points crises and events reward.</summary>
    public const string CrisisVeteran = "crisis-veteran";

    /// <summary>IntValue0: times per run a death is turned away; FloatValue0: the Vitality left after one.</summary>
    public const string SecondWind = "second-wind";

    /// <summary>FloatValue0: the chance a searched container gives one more copy of its loot.</summary>
    public const string LuckyFinds = "lucky-finds";

    /// <summary>FloatValue0: the share of the last run's skill levels a new run starts with.</summary>
    public const string MuscleMemory = "muscle-memory";

    /// <summary>IntValue0: trade points already found when a run starts.</summary>
    public const string ScoutsNotes = "scouts-notes";

    /// <summary>FloatValue0: the chance a finished craft gives one of its materials back.</summary>
    public const string Tinkerer = "tinkerer";

    /// <summary>IntValue0: points added to the fresh-ingredient and exact-recipe cooking bonuses; IntValue1: Cooking levels sooner that multi-pot cooking unlocks.</summary>
    public const string FamilyRecipe = "family-recipe";

    /// <summary>IntValue0: seconds cut from each trade drone trip.</summary>
    public const string DronePilot = "drone-pilot";

    /// <summary>
    /// FloatValue0: trades each trade drone can make a day on top of the one the game allows. It reads FloatValue0 because the
    /// game's AE_StrangerTradeDroneExtraTrip did, which this replaces; the game stopped reading it in 1.2.
    /// </summary>
    public const string TradeTrips = "trade-trips";

    /// <summary>IntValue0: affinity added to each basket sent to the neighbor or the companion.</summary>
    public const string GoodNeighbor = "good-neighbor";

    /// <summary>IntValue0: exposure added to the most a trip out can take.</summary>
    public const string MaxExposure = "max-exposure";

    /// <summary>FloatValue0: the share taken off every vehicle's price.</summary>
    public const string VehicleDiscount = "vehicle-discount";

    /// <summary>FloatValue0: the share cut from travel time before the disaster.</summary>
    public const string TravelTime = "travel-time";

    /// <summary>FloatValue0: the share cut from every drone trip.</summary>
    public const string DroneSpeed = "drone-speed";

    /// <summary>FloatValue0: the share more power Wind Power's turbines make. Offered only with Wind Power 0.9.3 or newer installed.</summary>
    public const string WindPower = "wind-power";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Interest, SafetyNet, ExtraPick, CrisisVeteran, SecondWind, LuckyFinds, MuscleMemory, ScoutsNotes, Tinkerer, FamilyRecipe, DronePilot, TradeTrips,
        GoodNeighbor, MaxExposure, VehicleDiscount, TravelTime, DroneSpeed, WindPower,
    };

    /// <summary>
    /// Game effects the game no longer runs, and the New Loop Plus effect that now does their job. A talents file
    /// written before the change keeps working: its give is read as the new one, with the same fields.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> Replaced = new Dictionary<string, string>
    {
        ["game:AE_StrangerTradeDroneExtraTrip"] = "nlp:" + TradeTrips,
    };
}

/// <summary>How much of each New Loop Plus effect the player has, from the talents they own.</summary>
public static class NlpPerks
{
    public const string Whole = "IntValue0";

    public const string SecondWhole = "IntValue1";

    public const string Share = "FloatValue0";

    /// <summary>
    /// The sum of <paramref name="field"/> over every talent that gives <paramref name="effect"/>, each read at the level
    /// owned. A talent not owned (level 0) adds nothing, and neither does a level that leaves the field out.
    /// </summary>
    public static double Value(IReadOnlyList<NlpGrant> grants, Func<int, int> ownedLevel, string effect, string field)
    {
        var total = 0.0;

        foreach (var grant in grants.Where(grant => grant.Effect == effect && grant.Levels.Count > 0))
        {
            var lv = ownedLevel(grant.TalentId);

            if (lv <= 0) continue;

            var fields = grant.Levels[Math.Min(lv, grant.Levels.Count) - 1];

            if (fields.LastOrDefault(set => set.Field == field)?.Value is FieldValue.Number number) total += number.Value;
        }

        return total;
    }
}
