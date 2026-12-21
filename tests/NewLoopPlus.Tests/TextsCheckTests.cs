using System.Linq;
using ExiledToolkit.Core;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;
using NewLoopPlus.Core;
using Xunit;

namespace NewLoopPlus.Tests;

public class TextsCheckTests
{
    [Fact]
    public void Every_line_has_both_languages_and_matching_slots()
    {
        var texts = typeof(TextsCheckTests).Assembly.GetTypes()
            .Where(type => type.IsAbstract && type.IsSealed && !type.IsNested && type.Name.EndsWith("Texts") && type.Namespace is { } space && space.EndsWith(".Core") && !space.StartsWith("ExiledToolkit"))
            .ToArray();

        Assert.NotEmpty(texts);
        var problems = TextsCheck.Problems(texts);
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    // The Talents tab's Chinese comes ahead of the reward editor's on its page, so a line both have must have the same
    // Chinese, or the editor's effects change their Chinese on this page only.
    [Fact]
    public void The_talents_tab_lines_agree_with_each_other_and_the_reward_editor()
    {
        var tab = TalentsTabTexts.Shown().Concat(TalentFileText.Lines).Select((phrase, i) => ("Talents tab " + i, phrase));
        var editor = EditorWords.Shown().Concat(EditorGameText.Lines.Select(line => new Phrase(line.En, line.Zh))).Select((phrase, i) => ("Reward editor " + i, phrase));

        var problems = TextsCheck.Problems(tab.Concat(editor));
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }
}
