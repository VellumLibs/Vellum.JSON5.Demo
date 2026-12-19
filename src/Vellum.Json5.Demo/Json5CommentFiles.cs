// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Vellum.Json5.Nodes;

namespace Vellum.Json5.Demo;

/// <summary>
/// A document saved as plain JSON with its comments in a file of their own beside it, and the two merged back into
/// JSON5. The comment file is named after the JSON file: <c>settings.json</c> goes with <c>settings.comments.json</c>.
/// </summary>
public static class Json5CommentFiles
{
    private static readonly Json5ReaderOptions KeepComments = new() { CommentHandling = Json5CommentHandling.Allow };
    private static readonly Json5WriterOptions IndentedJson = new() { Mode = Json5OutputMode.Json, Indented = true };
    private static readonly Json5WriterOptions Indented = new() { Indented = true };

    /// <summary>The merged text, and the comments that could not be placed, one line each.</summary>
    public sealed record Merged(string Text, IReadOnlyList<string> Unplaced);

    /// <summary>The comment file that goes with a JSON file: the same name, ending <c>.comments.json</c>.</summary>
    public static string CommentPathFor(string jsonPath) => Path.Combine(
        Path.GetDirectoryName(jsonPath) ?? "",
        Path.GetFileNameWithoutExtension(jsonPath) + ".comments.json");

    /// <summary>Writes the text as indented plain JSON, and its comments to the comment file beside it.</summary>
    /// <exception cref="Json5Exception">The text is not valid JSON5; nothing is written.</exception>
    /// <exception cref="ArgumentException">The text holds NaN or an infinity, which JSON cannot say; nothing is written.</exception>
    public static void Export(string text, string jsonPath)
    {
        // Both are built before either is written, so a refusal leaves no half of the pair behind.
        Json5Node? root = Json5Node.Parse(text, KeepComments);
        string json = root?.ToJson5String(IndentedJson) ?? "null";
        byte[] comments = (root is null ? new Json5CommentMap() : Json5CommentMap.FromNode(root)).ToUtf8Bytes();

        var file = new Json5File("", HasByteOrderMark: false);
        file.Save(jsonPath, json);
        file.Save(CommentPathFor(jsonPath), System.Text.Encoding.UTF8.GetString(comments));
    }

    /// <summary>Reads a JSON file and its comment file, and merges them into indented JSON5.</summary>
    /// <exception cref="Json5Exception">Either file is not valid, or the comment file is not one.</exception>
    public static Merged Merge(string jsonPath, string commentPath)
    {
        Json5Node? root = Json5Node.Parse(Json5File.Load(jsonPath).Text);
        Json5CommentMap map = Json5CommentMap.Parse(Json5File.Load(commentPath).Text);

        if (root is null)
        {
            // A null document has no node to hold comments.
            return new Merged("null", [.. map.Entries.Select(Describe)]);
        }

        IReadOnlyList<Json5CommentMapEntry> unplaced = map.MergeInto(root);
        return new Merged(root.ToJson5String(Indented), [.. unplaced.Select(Describe)]);
    }

    private static string Describe(Json5CommentMapEntry entry) =>
        $"{entry.Path}, {entry.Place.ToString().ToLowerInvariant()}: {entry.Comment}";
}
