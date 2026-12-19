// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public class Json5CheckTests
{
    [Theory]
    [InlineData("{\"a\": [1, 2.5, 'x', Infinity, 0x1F, +.5],}")]
    [InlineData("// a comment\n{a: 1, b: NaN}")]
    public void A_document_that_reads_as_JSON5_is_valid(string text) =>
        Assert.True(Json5Check.Of(text).IsValid);

    [Fact]
    public void An_empty_document_is_not_valid()
    {
        Assert.False(Json5Check.Of("").IsValid);
    }

    [Fact]
    public void The_first_error_is_placed_at_its_character_offset()
    {
        Json5Check check = Json5Check.Of("[1,\n2 3]");

        Assert.False(check.IsValid);
        Assert.Equal(6, check.CharOffset);
        Assert.Equal("Expected ',' or ']'.", check.Reason);
    }

    // Two bytes for the é, so the error's byte offset is one more than its character offset.
    [Fact]
    public void A_character_offset_counts_characters_not_bytes()
    {
        Json5Check check = Json5Check.Of("\"é\" 1");

        Assert.False(check.IsValid);
        Assert.Equal(4, check.CharOffset);
    }
}
