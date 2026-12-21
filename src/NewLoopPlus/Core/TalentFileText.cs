using ExiledToolkit.Kit;

namespace NewLoopPlus.Core;

/// <summary>
/// The lines the Talents tab writes into the game's reward files, in English and Chinese, keyed by the English: each
/// effect's description and level line, and a new reward's name. The card preview uses them too, since it shows a
/// reward as the game will. The game reads only these two languages, so a translation never changes them. {0|hour}
/// fills in a number and writes "1 hour" or "2 hours" in English. The name does not end in Texts, so the translation
/// template leaves them out.
/// </summary>
public static class TalentFileText
{
    public static readonly Phrase[] Lines =
    {
        new("Before the disaster, your Special Supplier contact leaves {0|rare medicine} in your home's cabinets.", "灾难前，特殊供应商会在居所的柜子里留下{0}件稀有药物"),
        new("Before the disaster, your home's cabinets hold {0|raw material} salvaged from junk.", "灾难前，从废品中回收的{0}件基础材料会留在居所的柜子里"),
        new("Your home's doors and windows are reinforced: +{0} Max Durability.", "居所的门窗得到加固，耐久上限+{0}"),
        new("After yoga, Satiety drops {0}% slower while Vim and Vigor lasts.", "修炼瑜伽后，「神清气爽」期间饱腹下降减少{0}%"),
        new("{0}h", "{0}小时"),
        new("While Lonely, recover 1 Morale every {0|hour}.", "处于「孤独」状态时，每{0}小时恢复1点心态"),
        new("Each new loop pays {0}% interest on the Planning Points you kept.", "新轮回开始时，获得保留信念点的{0}%"),
        new("{0|point}", "{0}点"),
        new("A run that pays fewer than {0} Planning Points is topped up to {0} as the next loop starts.", "一局结算所得的信念点不足{0}点时，在开始新轮回时补足到{0}点"),
        new("{0|more reward choice} at the end of each day.", "每日结算时多{0}个奖励选项"),
        new("Crises and events pay {0}% more Planning Points.", "危机与事件获得的信念点+{0}%"),
        new("{0|time} per run", "每局{0}次"),
        new("When your Life runs out, live on with {1} Life, {0|time} per run.", "生命耗尽时免于死亡，保留{1}点生命，每局{0}次"),
        new("{0}% chance of one more of an item when you search a container.", "搜索容器时，{0}%几率多获得一件物品"),
        new("Start each run with {0}% of the skill levels the last run gained.", "开局保留上一局熟练度提升的{0}%"),
        new("Start with {0|drone trading post} on your map.", "开局时地图上已显示{0}个无人机交易点"),
        new("{0}% chance that crafting at a workbench gives one of the materials back.", "在工作台制作时，{0}%几率返还一份材料"),
        new("Fresh ingredients and exact recipes each add {0} more cooking quality.", "新鲜食材和按菜谱烹饪的品质加成各+{0}"),
        new("Fresh ingredients and exact recipes each add {0} more cooking quality, and multi-pot cooking unlocks {1|Cooking Level} sooner.", "新鲜食材和按菜谱烹饪的品质加成各+{0}，多锅烹饪提前{1}级解锁"),
        new("-{0} min", "-{0}分钟"),
        new("Trade drone trips take {0|minute} less.", "无人机交易往返时间缩短{0}分钟"),
        new("+{0|trade}", "+{0}次"),
        new("Each trade drone can make {0|more trade} a day.", "每架交易无人机每日可交易次数+{0}"),
        new("Each basket gives {0} more affinity.", "每次吊篮送物好感度额外+{0}"),
        new("Max Exposure +{0}.", "最大暴露上限 +{0}"),
        new("Vehicles cost {0}% less.", "载具价格降低{0}%"),
        new("Travel before the disaster takes {0}% less time.", "灾前出行耗时减少{0}%"),
        new("Drone trips take {0}% less time.", "无人机行程耗时减少{0}%"),
        new("Wind turbine output increased by {0}%.", "风力发电机产电提高{0}%"),
        new("New reward", "新奖励"),
        new("Pick what it gives and its description shows up here.", "选好效果后，描述会显示在这里。"),
        new("Cost {0} Planning Points", "消耗 {0} 信念点"),
    };
}
