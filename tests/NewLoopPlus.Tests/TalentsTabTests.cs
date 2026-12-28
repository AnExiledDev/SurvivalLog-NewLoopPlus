using ExiledToolkit.Web;
using Jint;
using NewLoopPlus.Core;
using Xunit;

namespace NewLoopPlus.Tests;

/// <summary>
/// talents-tab.js as the plugin ships it, on the reward editor from Exiled's Toolkit's source (editor.js), run in
/// Jint with the words the plugin puts on the page ahead of them. The tab is fed data the way the plugin sends it,
/// but never drawn: drawing it needs a page.
/// </summary>
public class TalentsTabTests
{
    private readonly Engine _engine = new();

    public TalentsTabTests()
    {
        _engine.Execute("var window = this;");
        _engine.Execute(Resource("ExiledToolkit.text.js"));
        _engine.Execute(EditorWords.ChineseScript);
        _engine.Execute(Resource("ExiledToolkit.editor.js"));
        // Keep the tab's side (T) and its editor (ed) so the tests can reach them.
        _engine.Execute("var make = window.ExiledEditor.make; window.ExiledEditor.make = function (t) { window.T = t; window.ed = make(t); return window.ed; };");
        _engine.Execute(TalentsTabTexts.Words().ChineseScript);
        _engine.Execute(Resource("NewLoopPlus.talents-tab.js"));
    }

    // The game reads the reward files in English and Chinese only, so every line the tab writes for the mod's effects
    // needs its Chinese in TalentFileText. A missing one writes English into the Chinese file.
    [Fact]
    public void Every_effect_the_mod_adds_writes_its_lines_in_both_languages()
    {
        var problems = Text("""
            ed.FX.filter(function (f) { return f.src === 'nlp'; }).map(function (f) {
              var v = {};
              f.params.forEach(function (p) { v[p.key] = Array.isArray(p.def) ? p.def[0] : p.def; });
              var out = [];
              [f.desc(v, false), f.line(v, false)].forEach(function (t) { if (/[{}\u4e00-\u9fff]/.test(t)) out.push(f.id + ' en: ' + t); });
              [f.desc(v, true), f.line(v, true)].forEach(function (t) { if (/[A-Za-z{}]/.test(t)) out.push(f.id + ' zh: ' + t); });
              if (!/[\u4e00-\u9fff]/.test(f.desc(v, true))) out.push(f.id + ' zh desc: ' + f.desc(v, true));
              return out.join('\n');
            }).filter(Boolean).join('\n')
            """);

        Assert.True(problems == "", problems);
    }

    // A count reads right at 1 in English.
    [Theory]
    [InlineData("nlp:alone", "BuffInterval", "While Lonely, recover 1 Morale every 1 hour.", "处于「孤独」状态时，每1小时恢复1点心态")]
    [InlineData("nlp:supplier", "IntValue1", "Before the disaster, your Special Supplier contact leaves 1 rare medicine in your home's cabinets.", "灾难前，特殊供应商会在居所的柜子里留下1件稀有药物")]
    [InlineData("nlp:second-wind", "IntValue0", "When your Life runs out, live on with 30 Life, 1 time per run.", "生命耗尽时免于死亡，保留30点生命，每局1次")]
    public void An_effect_with_a_number_of_one_reads_right(string id, string key, string english, string chinese)
    {
        _engine.Execute($"var v = {{ IntValue0: 227, FloatValue0: 30 }}; v.{key} = 1; var f = ed.FX_BY_ID['{id}'];");

        Assert.Equal(english, Text("f.desc(v, false)"));
        Assert.Equal(chinese, Text("f.desc(v, true)"));
    }

    [Theory]
    [InlineData(1, "1 level<")]
    [InlineData(2, "2 levels<")]
    public void A_reward_in_the_list_says_how_many_levels_it_has(int levels, string expected)
    {
        var rows = string.Join(",", Enumerable.Repeat("{ cost: 10, buff: 0, desc: { en: 'Sturdy.', zh: '结实。' }, script: 'Buff_Empty', values: {} }", levels));

        Load(scripts: "['Buff_Empty']", game: "[ { id: 3101, type: 1, name: { en: 'Sturdy', zh: '坚固' }, levelText: { en: '', zh: '' }, levels: [" + rows + "] } ]");

        Assert.Contains(expected, Rows());
    }

    private const string OneOfEach = """
        [
          { id: 3101, type: 1, show: 1, name: { en: 'Sturdy', zh: '坚固' }, levelText: { en: '', zh: '' }, levels: [ { cost: 1, buff: 0, desc: { en: 'Doors last.', zh: '门更耐用。' }, script: 'Buff_Empty', values: {} } ] },
          { id: 3102, type: 1, show: 2, name: { en: 'Forager', zh: '采集者' }, levelText: { en: '', zh: '' }, levels: [ { cost: 12, buff: 0, desc: { en: 'More berries.', zh: '更多浆果。' }, script: 'Buff_Empty', values: {} } ] }
        ]
        """;

    // The game shows rewards in two columns, so the list keeps them apart and a player finds one where the game has it.
    [Fact]
    public void The_list_puts_each_reward_under_its_column()
    {
        Load(scripts: "['Buff_Empty']", game: OneOfEach);
        _engine.Execute("T.st.view = 'all';");

        var rows = Rows();
        int At(string text) => rows.IndexOf(text, StringComparison.Ordinal);

        Assert.True(At("Preparation") >= 0 && At("Preparation") < At("Sturdy"));
        Assert.True(At("Sturdy") < At("Survival"));
        Assert.True(At("Survival") < At("Forager"));
    }

    [Fact]
    public void A_search_leaves_out_a_column_it_finds_nothing_in()
    {
        Load(scripts: "['Buff_Empty']", game: OneOfEach);
        _engine.Execute("T.st.view = 'all'; T.st.q = 'berries';");

        var rows = Rows();

        Assert.Contains("Forager", rows);
        Assert.DoesNotContain("Preparation", rows);
        Assert.DoesNotContain("Sturdy", rows);
    }

    // The headings count as rows. The tab scrolls to "at", so it has to point at the reward and not at a heading.
    [Fact]
    public void The_list_knows_which_row_the_open_reward_is_on()
    {
        Load(scripts: "['Buff_Empty']", game: OneOfEach);
        _engine.Execute("T.st.view = 'all'; T.st.sel = 3102;");

        Assert.Contains("Forager", Text("T.listView().rowAt(T.listView().at)"));
    }

    [Fact]
    public void A_reward_in_the_list_says_what_its_first_level_costs()
    {
        Load(scripts: "['Buff_Empty']", game: OneOfEach);
        _engine.Execute("T.st.view = 'all';");

        var rows = Rows();

        Assert.Contains(">1 point<", rows);
        Assert.Contains(">12 points<", rows);
    }

    // The plugin puts the tab's words on the page again whenever it sends its scripts again, as a new object, and a
    // translation adds its words to that object. The tab must read the words from the page each time, or it keeps the
    // first ones and a translation never shows.
    [Fact]
    public void The_tab_shows_a_translation_put_on_the_page_after_it_loaded()
    {
        const string title = "window.__modmanagerTabs[window.__modmanagerTabs.length - 1].title";

        Assert.Equal("天赋", Text(title + ".zh"));

        _engine.Execute(TalentsTabTexts.Words().ChineseScript);
        _engine.Execute("window.__slnlpTalentsWords.pack = { 'Talents': 'Talente', 'Loop rewards': 'BELOHNUNGEN' };");

        Assert.Equal("Talente", Text(title + ".en"));
        Assert.Equal("Talente", Text(title + ".zh"));
        Assert.Equal("BELOHNUNGEN", Text("ed.L('Loop rewards')"));
    }

    // An effect's page quotes the cards of the game rewards that use it, with the card's line for each level, so a
    // player can tell what the numbers do. An effect with no name says where to look instead of "raw fields".
    [Fact]
    public void An_effect_page_shows_the_card_text_of_the_rewards_that_use_it()
    {
        Load(scripts: "['AE_HomePackageMax', 'AE_NoNameYet']", game: """
            [
              { id: 3101, type: 1, name: { en: 'Big Entryway', zh: '大玄关' }, levelText: { en: '1 / 2', zh: '1 / 2' }, levels: [
                { cost: 10, buff: 0, desc: { en: 'The Entryway holds more packages.', zh: '玄关能放更多包裹。' }, script: 'AE_HomePackageMax', values: { FloatValue0: 1 } },
                { cost: 14, buff: 0, desc: { en: 'The Entryway holds even more packages.', zh: '玄关能放更多的包裹。' }, script: 'AE_HomePackageMax', values: { FloatValue0: 2 } } ] },
              { id: 3102, type: 1, name: { en: 'Odd Luck', zh: '怪运' }, levelText: { en: '', zh: '' }, levels: [
                { cost: 10, buff: 0, desc: { en: 'Something rare happens.', zh: '会发生罕见的事。' }, script: 'AE_NoNameYet', values: { IntValue0: 3 } } ] }
            ]
            """);
        _engine.Execute("T.st.picker = { selId: 'game:AE_HomePackageMax' };");

        var named = Text("T.detailHtml(T.st.entries[0], ed.cat.list)");

        Assert.Contains("What the game says", named);
        Assert.Contains("Big Entryway", named);
        Assert.Contains("The Entryway holds more packages.", named);
        Assert.Contains("By level: 1 / 2", named);
        Assert.DoesNotContain("has no name yet", named);

        _engine.Execute("T.st.picker = { selId: 'raw:AE_NoNameYet' };");

        var raw = Text("T.detailHtml(T.st.entries[0], ed.cat.list)");

        Assert.Contains("What the game says", raw);
        Assert.Contains("Something rare happens.", raw);
        Assert.Contains(Text("ed.RAW_NOTE[0]"), raw);
        Assert.DoesNotContain("no friendly names", raw);
    }

    // The mod gives Resourceful a new effect, so its page must not quote the game's old card for that reward.
    [Fact]
    public void A_mod_effect_does_not_quote_the_game_card_it_replaces()
    {
        Load(scripts: "['PreDisaster_AddRandomItem']", game: """
            [
              { id: 2004, type: 1, name: { en: 'Resourceful', zh: '物尽其用' }, levelText: { en: '', zh: '' }, levels: [
                { cost: 10, buff: 0, desc: { en: 'Turn junk items into raw materials.', zh: '把废品变成原材料。' }, script: 'PreDisaster_AddRandomItem', values: { IntValue0: 1 } } ] }
            ]
            """);
        _engine.Execute("T.st.picker = { selId: 'nlp:junk' };");

        var html = Text("T.detailHtml(T.st.entries[0], ed.cat.list)");

        Assert.DoesNotContain("What the game says", html);
        Assert.DoesNotContain("Turn junk items into raw materials.", html);
    }

    // The tab used to add its own drone and generator effects next to the editor's, so both showed up in the effect
    // list under different names and numbers.
    [Fact]
    public void Each_game_script_shows_once_in_the_effect_list()
    {
        Load(scripts: "['AE_DroneForagingExtraTrip', 'AE_PowerGeneratorEfficiency']", game: "[]");

        foreach (var script in new[] { "AE_DroneForagingExtraTrip", "AE_PowerGeneratorEfficiency" })
        {
            Assert.Equal(1.0, _engine.Evaluate($"ed.cat.list.filter(function (f) {{ return f.scripts.indexOf('{script}') >= 0; }}).length").AsNumber());
            Assert.False(Bool($"ed.cat.list.find(function (f) {{ return f.scripts.indexOf('{script}') >= 0; }}).raw"));
        }
    }

    // A talents file written before 1.2.24311 gives the trade drone effect the game no longer runs. The tab shows it as
    // the mod's trade effect, which does that job now, so it can still be edited.
    [Fact]
    public void A_give_of_the_trade_drone_effect_the_game_dropped_shows_as_the_mod_trade_effect()
    {
        _engine.Execute("""
            window.document = window.document || { addEventListener: function () {}, removeEventListener: function () {} };
            window.__slnlpTalents.data({ scripts: ['Buff_Empty'], icons: [], problems: [],
              game: [ { id: 2001, type: 1, name: { en: 'Sturdy', zh: '坚固' }, levelText: { en: '', zh: '' }, levels: [
                { cost: 10, buff: 0, desc: { en: 'Doors hold longer.', zh: '门更结实。' }, script: 'Buff_Empty', values: {} } ] } ],
              file: { talents: [ { id: 5125, copyFrom: 2001, fields: { ShowType: 2, WebIcon: '../../Res/icon/drone.png' },
                levels: [ { cost: 13 }, { cost: 16 } ],
                gives: [ { effect: 'game:AE_StrangerTradeDroneExtraTrip', levels: [ { FloatValue0: 1 }, { FloatValue0: 2 } ] } ] } ] } });
            """);

        const string entry = "T.st.entries.find(function (e) { return e.id === 5125; })";

        Assert.False(Bool(entry + ".frozen"));
        Assert.Equal("nlp:trade-trips", Text(entry + ".gives[0].fx.id"));
    }

    private string Rows() => Text("(function (v) { var html = ''; for (var i = 0; i < v.count; i++) html += v.rowAt(i); return html; })(T.listView())");

    private void Load(string scripts, string game)
    {
        _engine.Execute($$"""
            window.document = window.document || { addEventListener: function () {}, removeEventListener: function () {} };
            window.__slnlpTalents.data({ scripts: {{scripts}}, game: {{game}}, icons: [], file: { talents: [ { id: 3101 } ] }, problems: [] });
            """);
    }

    private bool Bool(string expression) => _engine.Evaluate($"!!({expression})").AsBoolean();

    private string Text(string expression) => _engine.Evaluate($"String({expression})").AsString();

    private static string Resource(string name)
    {
        using var stream = typeof(TalentsTabTests).Assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException(name + " is not embedded in the test assembly");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
