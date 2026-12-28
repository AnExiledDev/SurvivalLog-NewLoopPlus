using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;

namespace NewLoopPlus.Core;

/// <summary>
/// The words the Talents tab (talents-tab.js) shows on screen, keyed by their English so a translation can change
/// them there. The lines it writes into the game's files are in <see cref="TalentFileText"/>. Words the reward editor
/// from Exiled's Toolkit already has, such as Chance and Level, come from the Toolkit.
/// </summary>
public static class TalentsTabTexts
{
    /// <summary>How many levels a reward has, in the reward list.</summary>
    public static readonly Counted Levels = new(new("{0} level", "{0}级"), new("{0} levels", "{0}级"));

    /// <summary>What a reward's first level costs, in its row.</summary>
    public static readonly Counted Points = new(new("{0} point", "{0} 点"), new("{0} points", "{0} 点"));

    /// <summary>The heading over how an effect reads at the chosen reward's levels.</summary>
    public static readonly Counted ReadsAt = new(new("How it reads at {0} level", "显示效果：{0}级"), new("How it reads at {0} levels", "显示效果：{0}级"));

    /// <summary>The names of the effects New Loop Plus adds.</summary>
    public static readonly Phrase[] Names =
    {
        new("Special supplier", "特殊供应商"),
        new("Salvaged raw materials", "回收的基础材料"),
        new("Reinforce doors and windows", "加固门窗"),
        new("Yoga slows hunger", "瑜伽减缓饥饿"),
        new("Morale while alone", "独处恢复心态"),
        new("Interest on kept points", "信念点利息"),
        new("Minimum points a run pays", "信念点保底"),
        new("More reward choices", "更多奖励选项"),
        new("More points from crises", "危机信念点加成"),
        new("Survive a death", "死里逃生"),
        new("Lucky finds when searching", "搜索幸运"),
        new("Keep skill levels between runs", "保留熟练度"),
        new("Trading posts known from the start", "开局已知交易点"),
        new("Materials back from crafting", "制作返还材料"),
        new("Better cooking quality", "烹饪品质加成"),
        new("Shorter drone trips", "无人机往返更快"),
        new("More drone trades", "无人机交易次数"),
        new("More affinity per basket", "吊篮好感度"),
        new("Higher Max Exposure", "最大暴露上限提高"),
        new("Cheaper vehicles", "载具降价"),
        new("Faster travel before the disaster", "灾前出行更快"),
        new("Faster drone trips", "无人机行程更快"),
        new("Better wind turbines", "风力增效"),
    };

    /// <summary>What each of those effects does, one line each.</summary>
    public static readonly Phrase[] What =
    {
        new("Rare medicine waiting in your home's cabinets before the disaster.", "灾前居所柜子里留有稀有药物。"),
        new("Raw materials salvaged from junk, waiting in your home's cabinets before the disaster.", "灾前居所柜子里留有从废品中回收的基础材料。"),
        new("Raises the Max Durability of your home's doors and windows.", "提高居所门窗的耐久上限。"),
        new("After yoga, Satiety drops slower for a while.", "修炼瑜伽后一段时间内饱腹下降更慢。"),
        new("Morale comes back on a timer while you are Lonely.", "处于「孤独」状态时定时恢复心态。"),
        new("A new loop pays a share of the Planning Points you kept.", "新轮回开始时，按保留的信念点支付利息。"),
        new("A run that pays less is topped up to this many Planning Points as the next loop starts.", "结算的信念点不足时补足到保底值。"),
        new("More rewards to choose from at the end of each day.", "每日结算时可选的奖励更多。"),
        new("Crises and events pay more Planning Points.", "危机与事件获得更多信念点。"),
        new("When your Life runs out, you live on instead, a set number of times per run.", "生命耗尽时免于死亡，每局有次数限制。"),
        new("A chance of one more of an item when you search a container.", "搜索容器时有几率多获得一件物品。"),
        new("A run starts with a share of the skill levels the last run gained.", "开局保留上一局熟练度提升的一部分。"),
        new("Drone trading posts are on your map from the start.", "开局时地图上已显示无人机交易点。"),
        new("A chance that crafting at a workbench gives one of the materials back.", "在工作台制作时有几率返还一份材料。"),
        new("Fresh ingredients and exact recipes add more cooking quality, and multi-pot cooking can unlock at a lower Cooking Level.", "新鲜食材和按菜谱烹饪带来的品质加成更高，多锅烹饪可在更低的烹饪熟练度解锁。"),
        new("Trade drone trips take less time, never under a minute.", "无人机交易往返时间缩短，最短1分钟。"),
        new("Each trade drone can make more trades a day (normally once).", "每架交易无人机每日可交易次数增加（原本为1次）。"),
        new("Each basket sent to the neighbor or your companion gives more affinity.", "每次用吊篮给邻居或同伴送物，增加的好感度提高。"),
        new("Max Exposure while exploring is higher, so trips out can last longer.", "探索时最大暴露上限提高，可以在外探索更久。"),
        new("Vehicles cost less, at most 90% off.", "购买载具更便宜，最多减90%。"),
        new("Travel takes less time before the disaster, with or without a vehicle, at most 90% less.", "灾前出行耗时减少，有无载具均生效，最多减90%。"),
        new("Every drone trip takes less time, at most 90% less and never under a minute.", "所有无人机行程耗时减少，最多减90%，最短1分钟。"),
        new("Wind turbines make more power. Needs Wind Power.", "风力发电机产电更多。需要Wind Power模组。"),
    };

    /// <summary>The labels of their numbers.</summary>
    public static readonly Phrase[] Labels =
    {
        new("Rare medicines", "稀有药物"),
        new("Raw materials", "基础材料"),
        new("Extra Max Durability", "额外耐久上限"),
        new("Satiety drops slower by", "饱腹下降减少"),
        new("Hours per Morale point", "每次恢复心态间隔"),
        new("Interest", "利息"),
        new("More choices", "额外选项"),
        new("More Planning Points", "信念点加成"),
        new("Times per run", "每局次数"),
        new("Life left", "剩余生命"),
        new("Share kept", "保留"),
        new("Trading posts", "交易点"),
        new("Multi-pot levels sooner", "多锅烹饪提前"),
        new("Seconds shorter", "缩短秒数"),
        new("More trades a day", "每日额外次数"),
        new("More affinity", "额外好感度"),
        new("More exposure", "上限提高"),
        new("Off the price", "降价"),
    };

    /// <summary>Units the Toolkit lacks.</summary>
    public static readonly Phrase[] Units =
    {
        new("points", "点"),
        new("s", "秒"),
        new("levels", "级"),
    };

    /// <summary>Everything else the tab shows.</summary>
    public static readonly Phrase[] Screen =
    {
        new("Talents", "天赋"),
        new("The talents file could not be read, so this tab will not save over it.", "无法读取天赋文件，本页不会覆盖它。"),
        new("Choose what it gives first: {0}", "请先选择效果：{0}"),
        new("Reading the loop rewards...", "正在读取轮回奖励..."),
        new("Changed {0}", "已修改 {0}"),
        new("All rewards {0}", "全部奖励 {0}"),
        new("All rewards", "全部奖励"),
        new("Loop rewards", "轮回奖励"),
        new("What each reward costs, how many levels it has, and what it gives. Applies at the next game start.", "每个奖励的消耗、等级数和效果。下次启动游戏时生效。"),
        new("Discard", "放弃"),
        new("Save", "保存"),
        new("New reward", "新奖励"),
        new("The talents file could not be read, so this tab will not save over it. Fix or delete NewLoopPlus.Talents.json, then restart the game.", "无法读取天赋文件，本页不会覆盖它。请修复或删除 NewLoopPlus.Talents.json，然后重启游戏。"),
        new("Preparation", "筹备能力"),
        new("Survival", "生存能力"),
        new("You have not changed any rewards yet.", "还没有改过任何奖励。"),
        new("Show all rewards", "查看全部奖励"),
        new("Cut", "未上线"),
        new("Finished by mod", "模组完成"),
        new("New", "新"),
        new("Changed", "已修改"),
        new("Switch your changes on or off", "开关你的修改"),
        new("Switch this reward on or off", "开关此奖励"),
        new("This reward uses parts of the file the tab cannot edit. Change it in NewLoopPlus.Talents.json.", "此奖励使用了本页无法编辑的文件内容。请在 NewLoopPlus.Talents.json 中修改。"),
        new("This is one of the game's rewards, and it hasn't been changed.", "这是游戏中的奖励，没有改动过。"),
        new("A reward of your own. Pick an icon, a name and what it gives. The text writes itself from the numbers.", "你自己的奖励。选图标、名称和效果。文字会根据数字自动生成。"),
        new("The game left this reward's effect in place but never offers it. Switching it on adds it to the loop screen as it is.", "游戏保留了此奖励的效果但从未提供。打开后它会原样出现在轮回界面。"),
        new("The game never finished this reward. New Loop Plus adds the missing effect. The numbers above are what it gives.", "游戏未完成此奖励。新轮回+补上了缺失的效果。上面的数字就是它给的。"),
        new("A new reward, copied from {0}", "一个新奖励，复制自 {0}"),
        new("You can change what it gives, its cost, levels and text here.", "这里可以改效果、消耗、等级和文字。"),
        new("You can change this reward's cost, levels and text here, but not what it gives.", "这里可以修改此奖励的消耗、等级和文字，但不能修改它的效果。"),
        new("The game's code runs this reward, so there is no effect to show. Any effect you add works on top of it.", "此奖励由游戏的代码运行，没有可显示的效果。添加的效果会额外生效。"),
        new("Look", "外观"),
        new("Icon, name, and which column it sits in", "图标、名称和所在栏"),
        new("Change", "更换"),
        new("Name", "名称"),
        new("Column", "栏"),
        new("New Loop Plus", "新轮回+"),
        new("Game", "游戏"),
        new("What it gives", "效果"),
        new("Effects from the game and New Loop Plus", "来自游戏和新轮回+的效果"),
        new("Nothing yet. A reward needs at least one effect.", "还没有效果。奖励至少需要一个效果。"),
        new("Choose what it gives", "选择效果"),
        new("Remove", "移除"),
        new("Add another effect", "再添加一个效果"),
        new("Text the player sees", "玩家看到的文字"),
        new("Description", "描述"),
        new("Description (Lv.{0})", "描述 (Lv.{0})"),
        new("Write the description and level line from the numbers above", "根据上面的数字自动生成描述和等级文字"),
        new("Level line", "等级文字"),
        new("Untick the box to write your own text.", "取消勾选即可自己写文字。"),
        new("Empty boxes use the game's text, shown in grey.", "留空则使用游戏原文（灰色显示）。"),
        new("Delete this reward", "删除此奖励"),
        new("Reset this reward", "重置此奖励"),
        new("Unsaved changes", "有未保存的修改"),
        new("they apply at the next game start", "下次启动游戏时生效"),
        new("saved", "已保存"),
        new("Replacing {0}", "替换 {0}"),
        new("Search by name, what it does, or a reward that uses it...", "按名称、效果或使用它的奖励搜索..."),
        new("All", "全部"),
        new("Close", "关闭"),
        new("The game only applies this in Endless mode.", "游戏只在无尽模式中生效。"),
        new("New Loop Plus runs this effect itself.", "由新轮回+自身实现。"),
        new("Written by New Loop Plus to finish a reward the game left empty.", "由新轮回+编写，用于补完游戏留空的奖励。"),
        new("This effect has no numbers, so a reward with only this effect is the same at every level.", "此效果没有数值，所以只有此效果的奖励每级都一样。"),
        new("Numbers it takes", "数值"),
        new("Rewards that use it", "使用它的奖励"),
        new("Notes", "提示"),
        new("There is no free reward number left.", "没有可用的奖励编号了。"),
    };

    /// <summary>Every line above but the counts.</summary>
    public static IEnumerable<Phrase> Shown() => Names.Concat(What).Concat(Labels).Concat(Units).Concat(Screen);

    public static IEnumerable<Counted> Counts() => new[] { Levels, Points, ReadsAt };

    /// <summary>The tab's words for the page, which talents-tab.js reads from window.__slnlpTalentsWords.</summary>
    public static EditorTabWords Words() => new("window.__slnlpTalentsWords", Shown(), TalentFileText.Lines, Counts());
}
