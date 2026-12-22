// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public class Json5ProblemsTests
{
    [Theory]
    [InlineData("{a: 1, b: [2, 3]}")]
    [InlineData("// comment\n[1, 2]")]
    public void A_valid_text_has_no_problems(string text)
    {
        Json5Problems problems = Json5Problems.Of(text, TestContext.Current.CancellationToken);

        Assert.True(problems.IsValid);
        Assert.Empty(problems.List);
    }

    [Fact]
    public void An_empty_text_is_a_problem()
    {
        Assert.False(Json5Problems.Of("", TestContext.Current.CancellationToken).IsValid);
    }

    [Fact]
    public void Every_error_is_listed_in_text_order()
    {
        Json5Problems problems = Json5Problems.Of("{\n  a: 1,\n  b: [1 2],\n  c: 'x,\n  d: undefined,\n}", TestContext.Current.CancellationToken);

        Assert.True(problems.List.Count >= 3);
        Assert.Equal(problems.List.OrderBy(p => p.CharOffset), problems.List);
    }

    // The library counts bytes; the editor counts characters. The é takes two bytes.
    [Fact]
    public void Offsets_count_characters_not_bytes()
    {
        Json5Problems problems = Json5Problems.Of("[\"é\" 1]", TestContext.Current.CancellationToken);

        Json5Problem problem = Assert.Single(problems.List);
        Assert.Equal(5, problem.CharOffset);
        Assert.Equal("1", "[\"é\" 1]".Substring(problem.CharOffset, problem.CharLength));
    }

    // An emoji is two UTF-16 characters and four bytes.
    [Fact]
    public void Offsets_count_surrogate_pairs_as_two_characters()
    {
        string text = "[\"\U0001F600\" 1]";
        Json5Problem problem = Assert.Single(Json5Problems.Of(text, TestContext.Current.CancellationToken).List);

        Assert.Equal("1", text.Substring(problem.CharOffset, problem.CharLength));
    }

    [Fact]
    public void A_missing_comma_is_fixed_before_the_error_is_found()
    {
        string text = "{a: 1\n b: 2}";
        Json5Problem problem = Assert.Single(Json5Problems.Of(text, TestContext.Current.CancellationToken).List);

        Assert.True(problem.FixOffset <= problem.CharOffset);
        Assert.Equal('b', text[problem.CharOffset]);
    }

    [Fact]
    public void A_scan_stops_when_cancelled()
    {
        using var cancel = new CancellationTokenSource();
        cancel.Cancel();

        Assert.Throws<OperationCanceledException>(() => Json5Problems.Of("[1 2 3 4]", cancel.Token));
    }
}

// Needs the library from 2.1.0 with the scanner that goes on after a missing comma: a stale package in the NuGet
// cache gives one error here.
public class Json5ProblemsLibraryTests
{
    [Fact]
    public void Every_missing_comma_in_an_object_is_listed()
    {
        Json5Problems problems = Json5Problems.Of("{\n  open: 'x,\n  commas: {a: 1 b: 2 c: 3}  // note\n}", TestContext.Current.CancellationToken);

        Assert.Equal(3, problems.List.Count);
    }
}
