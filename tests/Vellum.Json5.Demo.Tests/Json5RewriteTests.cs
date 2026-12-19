// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public class Json5RewriteTests
{
    private const string Source = "// note\n{ 'a': 1, \"b-c\": [NaN, 'x'], d: {}, }";

    [Fact]
    public void Compact_json5_keeps_comments_and_spellings()
    {
        Assert.Equal("// note\n{'a':1,\"b-c\":[NaN,'x'],d:{}}", Json5Rewrite.Of(Source, default));
    }

    [Fact]
    public void Pretty_json5_aligns_comments_and_wraps_at_100()
    {
        Assert.True(Json5Rewrite.Pretty.Indented);
        Assert.True(Json5Rewrite.Pretty.AlignComments);
        Assert.Equal(100, Json5Rewrite.Pretty.WrapColumn);
        Assert.Equal("// note\n{\n  a: [1, 2], // two\n  bcd: 'x',  /* x */\n  e: { f: 3 }\n}",
            Json5Rewrite.Of("// note\n{ a: [1,\n 2], // two\n bcd: 'x', /* x */ e: {f: 3}}", Json5Rewrite.Pretty));
    }

    [Fact]
    public void Indented_json5_puts_each_member_on_a_line()
    {
        Assert.Equal("// note\n{\n  'a': 1,\n  \"b-c\": [\n    NaN,\n    'x'\n  ],\n  d: {}\n}",
            Json5Rewrite.Of(Source, new Json5WriterOptions { Indented = true }));
    }

    [Fact]
    public void Comments_move_to_their_elements()
    {
        Assert.Equal("{\n  /* why */\n  a: 1, // one\n  b: 2\n}",
            Json5Rewrite.Of("{ a /* why */ : 1, // one\n b: 2 }", new Json5WriterOptions { Indented = true }));
    }

    [Fact]
    public void Jsonc_keeps_comments_in_json_syntax()
    {
        Assert.Equal("// note\n{\"a\":1,\"d\":{}}",
            Json5Rewrite.Of("// note\n{ 'a': 1, d: {}, }", new Json5WriterOptions { Mode = Json5OutputMode.Jsonc }));
    }

    [Fact]
    public void Json_mode_drops_comments_and_cannot_say_NaN()
    {
        Assert.Throws<ArgumentException>(() =>
            Json5Rewrite.Of(Source, new Json5WriterOptions { Mode = Json5OutputMode.Json }));
        Assert.Equal("{\"a\":1}", Json5Rewrite.Of("// note\n{a:1}", new Json5WriterOptions { Mode = Json5OutputMode.Json }));
    }

    [Fact]
    public void A_null_document_is_written_as_null()
    {
        Assert.Equal("null", Json5Rewrite.Of("// nothing\nnull", default));
    }

    [Fact]
    public void Invalid_text_is_refused()
    {
        Assert.Throws<Json5Exception>(() => Json5Rewrite.Of("{a:", default));
    }

    // The sample S4 walks through: its pretty form, so the scenario's expectations stay true.
    [Fact]
    public void The_pretty_sample_is_laid_out()
    {
        string text = File.ReadAllText(Path.Combine(Paths.Samples, "pretty.json5")).ReplaceLineEndings("\n");

        Assert.Equal("""
            // Game server settings, edited by hand over the years.
            {
              name: 'north-eu-1',                                          // Shown in the lobby.
              maxPlayers: 64,                                              // Hard limit of the map.
              tickRate: 30,                                                /* Per second. */
              spawn: { x: 120, y: 64, z: -8 },                             // Default spawn point.
              // Ports the server listens on.
              ports: [
                27015, 27016, 27017, 27018, 27019, 27020, 27021, 27022, 27023, 27024, 27025, 27026, 27027,
                27028, 27029, 27030, 27031, 27032
              ],
              maps: ['harbor', 'quarry', 'lighthouse'],
              rotation: [
                { map: 'harbor', minutes: 20 }, { map: 'quarry', minutes: 15 },
                { map: 'lighthouse', minutes: 25 }
              ],
              admins: [
                'ada',  // Owner.
                'grace',
                'linus' /* On leave until spring. */
              ],
              motd: 'Welcome! Be kind, and report cheaters with /report.', // Message of the day.
              limits: {
                chat: 5,              // Messages per 10 seconds.
                votes: 1,             // Map votes per round.
                reconnectSeconds: 120 // Seat kept after a drop.
              }
            }
            """.ReplaceLineEndings("\n"), Json5Rewrite.Of(text, Json5Rewrite.Pretty));
    }
}
