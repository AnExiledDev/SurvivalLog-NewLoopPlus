using ExiledToolkit.Kit;
using NewLoopPlus.Core;
using Xunit;

namespace NewLoopPlus.Tests;

public class TranslationTests
{
    [Fact]
    public void Every_line_is_translated_in_every_language_the_mod_comes_in()
    {
        var problems = TranslationCheck.Problems(typeof(TranslationTests).Assembly, "NewLoopPlus", typeof(TalentsTabTexts), typeof(Texts));

        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }
}
