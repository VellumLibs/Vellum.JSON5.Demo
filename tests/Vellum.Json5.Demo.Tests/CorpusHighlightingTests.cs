// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public class CorpusHighlightingTests
{
    private static IEnumerable<string> Cases(params string[] extensions)
    {
        // A clone made without submodules has the folder, empty.
        Assert.SkipUnless(File.Exists(Path.Combine(Paths.Corpus, "LICENSE.md")), "The json5-tests submodule is not checked out.");

        return Directory.EnumerateFiles(Paths.Corpus, "*", SearchOption.AllDirectories)
            .Where(path => extensions.Contains(Path.GetExtension(path)))
            .Order(StringComparer.Ordinal);
    }

    private static string Name(string path) => Path.GetRelativePath(Paths.Corpus, path).Replace('\\', '/');

    [Fact]
    public void Valid_cases_are_fully_highlighted_with_nothing_invalid()
    {
        var failures = new List<string>();
        int count = 0;

        foreach (string path in Cases(".json", ".json5"))
        {
            count++;

            foreach (Tokenizer.Token token in Tokenizer.Tokenize(File.ReadAllText(path)))
            {
                if (token.IsInvalid || (!token.IsClassified && !string.IsNullOrWhiteSpace(token.Text)))
                {
                    failures.Add($"{Name(path)}:{token.Line} «{token.Text}» {token.Scopes}");
                }
            }
        }

        Assert.NotEqual(0, count);
        Assert.True(failures.Count == 0, string.Join('\n', failures));
    }

    [Fact]
    public void Invalid_cases_are_marked_except_where_only_a_parser_can_tell()
    {
        string[] unmarked = Cases(".js", ".txt")
            .Where(path => !Tokenizer.Tokenize(File.ReadAllText(path)).Any(t => t.IsInvalid))
            .Select(Name)
            .ToArray();

        // Highlighting works token by token. These are wrong only in their structure.
        Assert.Equal(
        [
            "arrays/leading-comma-array.js",
            "arrays/lone-trailing-comma-array.js",
            "arrays/no-comma-array.txt",
            "comments/top-level-block-comment.txt",
            "comments/top-level-inline-comment.txt",
            "comments/unterminated-block-comment.txt",
            "misc/empty.txt",
            "objects/leading-comma-object.txt",
            "objects/lone-trailing-comma-object.txt",
        ], unmarked);
    }
}
