// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using TextMateSharp.Grammars;
using TextMateSharp.Registry;

namespace Vellum.Json5.Demo.Tests;

/// <summary>Runs the grammar over a text, line by line, as the editor does.</summary>
internal static class Tokenizer
{
    internal sealed record Token(int Line, string Text, string Scopes)
    {
        public bool IsInvalid => Scopes.Contains("invalid.", StringComparison.Ordinal);

        /// <summary>Whether any scope beyond the root and structure names applies.</summary>
        public bool IsClassified => Scopes.Split(' ')
            .Any(s => s != Json5GrammarOptions.ScopeName && !s.StartsWith("meta.", StringComparison.Ordinal));
    }

    private static readonly IGrammar Grammar =
        new Registry(new Json5GrammarOptions()).LoadGrammar(Json5GrammarOptions.ScopeName);

    public static List<Token> Tokenize(string text)
    {
        var tokens = new List<Token>();
        IStateStack? state = null;
        string[] lines = text.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);

        for (int i = 0; i < lines.Length; i++)
        {
            ITokenizeLineResult result = Grammar.TokenizeLine(lines[i], state, TimeSpan.FromSeconds(10));
            state = result.RuleStack;

            foreach (IToken token in result.Tokens)
            {
                int start = Math.Min(token.StartIndex, lines[i].Length);
                int end = Math.Min(token.EndIndex, lines[i].Length);

                if (end > start)
                {
                    tokens.Add(new Token(i + 1, lines[i][start..end], string.Join(' ', token.Scopes)));
                }
            }
        }

        return tokens;
    }
}
