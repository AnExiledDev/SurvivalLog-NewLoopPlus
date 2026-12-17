using System;
using System.IO;
using System.Reflection;
using NewLoopPlus.Core;

namespace NewLoopPlus.Adapters;

/// <summary>Reads the talents file from the config folder, first writing the default one there if it is missing.</summary>
internal static class TalentFileStore
{
    private const string DefaultResource = "NewLoopPlus.talents.default.json";
    private const string PastResource = "NewLoopPlus.talents.past.json";

    public static TalentFile Load(string path, Action<string> log)
    {
        try
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, DefaultText());
                log($"wrote the default talents file to {path}");
            }

            var file = TalentFile.Parse(UpToDate(path, File.ReadAllText(path), log));

            foreach (var problem in file.Problems) log("talents file: " + problem);

            return file;
        }
        catch (Exception ex)
        {
            log($"talents file could not be read, so no talent changes apply: {ex.Message}");

            return TalentFile.Empty;
        }
    }

    // Swaps each entry the player never changed for its current default (TalentFileUpgrade) and keeps the file from
    // before as .before-update (the Talents tab's .bak holds the file from before its first save, so it stays). If
    // anything goes wrong the file is read as it is.
    private static string UpToDate(string path, string text, Action<string> log)
    {
        try
        {
            var upgrade = TalentFileUpgrade.Apply(text, DefaultText(), Resource(PastResource));

            if (upgrade.Updated.Count == 0) return text;

            File.Copy(path, path + ".before-update", overwrite: true);
            File.WriteAllText(path + ".tmp", upgrade.Text);
            File.Move(path + ".tmp", path, overwrite: true);
            log($"brought talents {string.Join(", ", upgrade.Updated)} in the talents file up to date (they were the defaults of an earlier version); the file from before is {path}.before-update");

            return upgrade.Text;
        }
        catch (Exception ex)
        {
            log($"talents file could not be brought up to date, so it is read as it is: {ex.Message}");

            return text;
        }
    }

    private static string DefaultText() => Resource(DefaultResource);

    private static string Resource(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name) ?? throw new InvalidOperationException($"{name} is missing from the mod");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
