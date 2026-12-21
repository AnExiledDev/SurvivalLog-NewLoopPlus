using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace NewLoopPlus.Core;

/// <summary>The words the mod puts on screen.</summary>
public static class Texts
{
    public static readonly Phrase Button = new("End Run", "结束本局");

    public static readonly Phrase ConfirmTitle = new("End this run?", "结束本局？");

    public static readonly Phrase Cancel = new("Cancel", "取消");

    public static readonly Phrase EndsLikeDeath = new(
        "The run ends now and is settled as if your character had died.",
        "本局将立即结束，按角色死亡结算。");

    public static readonly Counted PointsLine = new(
        new("You will get {0} Planning Point: {1} from survival points, {2} from crises and {3} from days survived.",
            "将获得信念点{0}：生存点{1}，危机{2}，生存天数{3}。"),
        new("You will get {0} Planning Points: {1} from survival points, {2} from crises and {3} from days survived.",
            "将获得信念点{0}：生存点{1}，危机{2}，生存天数{3}。"));

    public static readonly Phrase PointsUnknown = new(
        "New Loop Plus couldn't work out your Planning Points. The death screen will show them.",
        "无法预估将获得的信念点，结算界面会显示实际数值。");

    public static readonly Phrase CasualLine = new("Casual mode gives no Planning Points.", "休闲模式不获得信念点。");

    public static readonly Phrase ModeSettlesLine = new(
        "This mode shows its own results screen when the run ends.",
        "本模式会在本局结束时显示自己的结算界面。");

    public static readonly Phrase CannotEndNow = new("The run cannot be ended right now.", "当前无法结束本局。");

    public static readonly Phrase StillPaused = new(
        "End Run could not close the pause menu, so the run was not ended. See BepInEx/new-loop-plus.log.",
        "无法关闭暂停菜单，本局未结束。详见 BepInEx/new-loop-plus.log。");

    /// <summary>Who a toast is from, on its first line.</summary>
    public static readonly Phrase Source = new("New Loop Plus", "新轮回+");

    public static readonly Phrase Failed = new("End Run failed. See BepInEx/new-loop-plus.log.", "结束本局失败，详见 BepInEx/new-loop-plus.log。");

    public static readonly Phrase TalentsSaved = new(
        "Saved. Changes apply the next time you start the game.",
        "已保存。更改将在下次启动游戏时生效。");

    public static readonly Phrase TalentsNotSaved = new("Not saved:", "未保存：");

    public static readonly Counted InterestPaid = new(
        new("Interest: +{0} Planning Point", "利息：+{0}信念点"),
        new("Interest: +{0} Planning Points", "利息：+{0}信念点"));

    public static readonly Counted SafetyNetPaid = new(
        new("Safety Net: +{0} Planning Point", "保底：+{0}信念点"),
        new("Safety Net: +{0} Planning Points", "保底：+{0}信念点"));

    public static readonly Phrase SecondWindUsed = new(
        "Second Wind: you pulled through. Uses left this run: {0}",
        "绝处逢生：你挺了过来。本局剩余次数：{0}");

    public static readonly Phrase MuscleMemoryUsed = new("Muscle Memory: some of your skill levels came back.", "肌肉记忆：部分技能等级恢复了。");

    public static readonly Counted ScoutsNotesUsed = new(
        new("Scout's Notes: {0} trading post is marked on the map.", "侦察笔记：地图上标出了{0}个交易点。"),
        new("Scout's Notes: {0} trading posts are marked on the map.", "侦察笔记：地图上标出了{0}个交易点。"));

    public static IReadOnlyList<Phrase> All { get; } = new[]
    {
        Button, ConfirmTitle, Cancel, EndsLikeDeath, PointsUnknown, CasualLine, ModeSettlesLine, CannotEndNow, StillPaused, Failed,
        TalentsSaved, TalentsNotSaved, SecondWindUsed, MuscleMemoryUsed,
    };
}
