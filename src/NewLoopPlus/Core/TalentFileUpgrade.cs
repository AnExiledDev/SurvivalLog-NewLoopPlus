using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace NewLoopPlus.Core;

/// <summary>
/// Brings a talents file up to date. A talent entry that is exactly an earlier default (talents.past.json, compared
/// without "enabled", comments or layout) was never changed by the player, so it becomes the current default and keeps
/// whether it is switched on. Everything else in the file stays as it was, comments included.
/// </summary>
public static class TalentFileUpgrade
{
    public sealed record Result(string Text, IReadOnlyList<int> Updated);

    private sealed record Entry(int? Id, bool? Enabled, string Canonical, int Start, int End);

    private static readonly JsonReaderOptions Reading = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
    private static readonly JsonDocumentOptions Parsing = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
    private static readonly Regex EnabledField = new("\"enabled\"\\s*:\\s*(true|false)");

    public static Result Apply(string fileText, string defaultText, string pastText)
    {
        try
        {
            var defaultBytes = Encoding.UTF8.GetBytes(defaultText);
            var defaults = new Dictionary<int, (Entry Entry, string Text)>();

            foreach (var entry in Entries(defaultBytes))
                if (entry.Id is int id) defaults.TryAdd(id, (entry, Encoding.UTF8.GetString(defaultBytes, entry.Start, entry.End - entry.Start)));

            var past = Entries(Encoding.UTF8.GetBytes(pastText)).Where(e => e.Id != null).Select(e => (e.Id!.Value, e.Canonical)).ToHashSet();
            var bytes = Encoding.UTF8.GetBytes(fileText);
            var text = new StringBuilder();
            var updated = new List<int>();
            var at = 0;

            foreach (var entry in Entries(bytes))
            {
                if (entry.Id is not int id || entry.Enabled is not bool enabled || !defaults.TryGetValue(id, out var now)) continue;
                if (entry.Canonical == now.Entry.Canonical || !past.Contains((id, entry.Canonical))) continue;

                text.Append(Encoding.UTF8.GetString(bytes, at, entry.Start - at)).Append(Switched(now.Text, enabled));
                at = entry.End;
                updated.Add(id);
            }

            if (updated.Count == 0) return new Result(fileText, updated);

            text.Append(Encoding.UTF8.GetString(bytes, at, bytes.Length - at));

            return new Result(text.ToString(), updated);
        }
        catch (JsonException)
        {
            // A file that is not valid JSON is left for TalentFile.Parse to report.
            return new Result(fileText, Array.Empty<int>());
        }
    }

    // Every default entry spells out "enabled" before anything nested, so the first one found belongs to the entry.
    private static string Switched(string entryText, bool enabled) =>
        EnabledField.Replace(entryText, "\"enabled\": " + (enabled ? "true" : "false"), 1);

    // The objects in the file's "talents" list, with where each starts and ends in the UTF-8 bytes.
    private static List<Entry> Entries(byte[] bytes)
    {
        var found = new List<Entry>();
        var reader = new Utf8JsonReader(bytes, Reading);

        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject) return found;

        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var isTalents = reader.ValueTextEquals("talents");

            reader.Read();

            if (!isTalents || reader.TokenType != JsonTokenType.StartArray)
            {
                reader.Skip();
                continue;
            }

            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                var start = (int)reader.TokenStartIndex;
                var isObject = reader.TokenType == JsonTokenType.StartObject;

                reader.Skip();

                if (isObject) found.Add(Read(bytes, start, (int)reader.BytesConsumed));
            }
        }

        return found;
    }

    private static Entry Read(byte[] bytes, int start, int end)
    {
        using var document = JsonDocument.Parse(new ReadOnlyMemory<byte>(bytes, start, end - start), Parsing);
        var root = document.RootElement;
        int? id = root.TryGetProperty("id", out var idValue) && idValue.ValueKind == JsonValueKind.Number && idValue.TryGetInt32(out var number) ? number : null;
        bool? enabled = !root.TryGetProperty("enabled", out var enabledValue) ? true
            : enabledValue.ValueKind == JsonValueKind.True ? true
            : enabledValue.ValueKind == JsonValueKind.False ? false
            : null;
        var canonical = new StringBuilder();

        Write(canonical, root, true);

        return new Entry(id, enabled, canonical.ToString(), start, end);
    }

    // The entry with its keys sorted and its numbers written one way, so layout, key order and 1 vs 1.0 don't count.
    private static void Write(StringBuilder text, JsonElement value, bool entry)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                text.Append('{');

                foreach (var field in value.EnumerateObject().Where(f => !(entry && f.Name == "enabled")).OrderBy(f => f.Name, StringComparer.Ordinal))
                {
                    text.Append(JsonSerializer.Serialize(field.Name)).Append(':');
                    Write(text, field.Value, false);
                    text.Append(',');
                }

                text.Append('}');
                break;
            case JsonValueKind.Array:
                text.Append('[');

                foreach (var item in value.EnumerateArray())
                {
                    Write(text, item, false);
                    text.Append(',');
                }

                text.Append(']');
                break;
            case JsonValueKind.Number:
                text.Append(value.GetDouble().ToString("R", CultureInfo.InvariantCulture));
                break;
            case JsonValueKind.String:
                text.Append(JsonSerializer.Serialize(value.GetString()));
                break;
            default:
                text.Append(value.GetRawText());
                break;
        }
    }
}
