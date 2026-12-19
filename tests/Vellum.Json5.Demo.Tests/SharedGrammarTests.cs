// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using TextMateSharp.Grammars;
using TextMateSharp.Registry;

namespace Vellum.Json5.Demo.Tests;

/// <summary>
/// The editor tokenizes on a background thread and on the UI thread with one grammar object.
/// TextMateSharp 2.0.3 returned wrong tokens then, without an error, so the demo asks for a later version.
/// </summary>
public class SharedGrammarTests
{
    private static IGrammar Load() => new Registry(new Json5GrammarOptions()).LoadGrammar(Json5GrammarOptions.ScopeName);

    private static List<string> Scopes(IGrammar grammar, string[] lines)
    {
        IStateStack? state = null;
        var scopes = new List<string>();

        foreach (string line in lines)
        {
            ITokenizeLineResult result = grammar.TokenizeLine(line, state, TimeSpan.FromSeconds(30));
            state = result.RuleStack;
            scopes.AddRange(result.Tokens.Select(t => $"{t.StartIndex} {string.Join(' ', t.Scopes)}"));
        }

        return scopes;
    }

    [Fact]
    public void Two_threads_sharing_a_grammar_get_the_same_tokens_as_one()
    {
        string[] lines = File.ReadAllLines(Path.Combine(Paths.Samples, "tour.json5"));
        List<string> expected = Scopes(Load(), lines);

        for (int i = 0; i < 25; i++)
        {
            IGrammar shared = Load();
            List<string> other = [];
            var thread = new Thread(() => other = Scopes(shared, lines));
            thread.Start();
            List<string> mine = Scopes(shared, lines);
            thread.Join();

            Assert.Equal(expected, mine);
            Assert.Equal(expected, other);
        }
    }
}
