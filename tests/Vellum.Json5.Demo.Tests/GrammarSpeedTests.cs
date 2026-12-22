// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Diagnostics;

namespace Vellum.Json5.Demo.Tests;

/// <summary>One long line of a word or number that ends badly must not make coloring slow (audit finding H1).</summary>
public class GrammarSpeedTests
{
    private const int Length = 100_000;

    [Theory]
    [InlineData("{", "a", "!")]
    [InlineData("[", "1", "x")]
    [InlineData("[", "1.", "x")]
    [InlineData("[", "0x", "g")]
    [InlineData("[", "tru", "e!")]
    [InlineData("{", "a-", "b")]
    [InlineData("[", "1e", "e")]
    [InlineData("[", "1.5", ".")]
    [InlineData("{", "\\u0061", "-")]
    public void A_long_run_that_ends_badly_is_colored_in_linear_time(string open, string unit, string end)
    {
        string text = open + string.Concat(Enumerable.Repeat(unit, Length)) + end;

        var clock = Stopwatch.StartNew();
        var tokens = Tokenizer.Tokenize(text);
        clock.Stop();

        Assert.NotEmpty(tokens);
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(2), $"Took {clock.Elapsed.TotalSeconds:F1} s.");
    }
}
