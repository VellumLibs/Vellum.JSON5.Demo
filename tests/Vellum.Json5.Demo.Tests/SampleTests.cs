// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public class SampleTests
{
    [Theory]
    [InlineData("tour.json5", false)]
    [InlineData("strings-and-names.json5", false)]
    [InlineData("comments.json5", false)]
    [InlineData("pretty.json5", false)]
    [InlineData("mistakes.json5", true)]
    public void A_sample_is_marked_invalid_only_if_it_shows_mistakes(string name, bool hasMistakes)
    {
        List<Tokenizer.Token> tokens = Tokenizer.Tokenize(File.ReadAllText(Path.Combine(Paths.Samples, name)));

        string invalid = string.Join('\n', tokens.Where(t => t.IsInvalid).Select(t => $"{t.Line} «{t.Text}»"));
        Assert.True(invalid.Length > 0 == hasMistakes, invalid);
        Assert.DoesNotContain(tokens, t => !t.IsClassified && !string.IsNullOrWhiteSpace(t.Text));
    }

    [Fact]
    public void Every_line_of_mistakes_that_says_so_is_marked()
    {
        string path = Path.Combine(Paths.Samples, "mistakes.json5");
        List<Tokenizer.Token> tokens = Tokenizer.Tokenize(File.ReadAllText(path));

        int[] expected = File.ReadAllLines(path)
            .Select((line, index) => (line, number: index + 1))
            .Where(x => x.line.Contains("// wrong:", StringComparison.Ordinal))
            .Select(x => x.number)
            .ToArray();

        Assert.NotEmpty(expected);
        Assert.Equal(expected, tokens.Where(t => t.IsInvalid).Select(t => t.Line).Distinct().Order());
    }
}
