// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public class GrammarTests
{
    private const string Number = "constant.numeric";
    private const string Name = "support.type.property-name";
    private const string Text = "string.quoted";
    private const string Comment = "comment.";
    private const string Constant = "constant.language";
    private const string Escape = "constant.character.escape";
    private const string Invalid = "invalid.illegal";

    [Theory]
    // Numbers
    [InlineData("[5.]", "5.", Number)]
    [InlineData("[.5]", ".5", Number)]
    [InlineData("[+1.5e-3]", "+1.5e-3", Number)]
    [InlineData("[-0xC0ffee]", "-0xC0ffee", Number)]
    [InlineData("[+Infinity]", "+Infinity", Number)]
    [InlineData("[-NaN]", "-NaN", Number)]
    [InlineData("[010]", "010", Invalid)]
    [InlineData("[-098]", "-098", Invalid)]
    [InlineData("[0x]", "0x", Invalid)]
    [InlineData("[10x]", "10x", Invalid)]
    [InlineData("[1e]", "1e", Invalid)]
    [InlineData("[.]", ".", Invalid)]
    [InlineData("[+]", "+", Invalid)]
    [InlineData("[5..]", "5..", Invalid)]
    // Literals
    [InlineData("[null]", "null", Constant)]
    [InlineData("[True]", "True", Invalid)]
    [InlineData("[nulls]", "nulls", Invalid)]
    [InlineData("[undefined]", "undefined", Invalid)]
    // Names
    [InlineData("{a: 1}", "a", Name)]
    [InlineData("{$_: 1}", "$_", Name)]
    [InlineData("{ümlåût: 1}", "ümlåût", Name)]
    [InlineData("{true: 1}", "true", Name)]
    [InlineData("{Infinity: 1}", "Infinity", Name)]
    [InlineData("{\\u0061b: 1}", "\\u0061b", Name)]
    [InlineData("{a\n: 1}", "a", Name)]
    [InlineData("{a /* c */ : 1}", "a", Name)]
    [InlineData("{'a b': 1}", "a b", Name)]
    [InlineData("{a\u00A0: 1}", "a", Name)]
    [InlineData("{multi-word: 1}", "multi-word", Invalid)]
    [InlineData("{10twenty: 1}", "10twenty", Invalid)]
    [InlineData("{a: b}", "b", Invalid)]
    // A key called "data" is like any other.
    [InlineData("{data: 'x'}", "x", "string.quoted.single")]
    // Strings
    [InlineData("['a\u2028b']", "a\u2028b", Text)]
    [InlineData("['\\A']", "\\A", Escape)]
    [InlineData("['\\/']", "\\/", Escape)]
    [InlineData("['\\x41']", "\\x41", Escape)]
    [InlineData("['\\0']", "\\0", Escape)]
    [InlineData("['\\1']", "\\1", Invalid)]
    [InlineData("['\\01']", "\\0", Invalid)]
    [InlineData("['\\x4']", "\\x", Invalid)]
    [InlineData("['\\u12']", "\\u", Invalid)]
    [InlineData("['a\\\nb']", "b", Text)]
    // Comments
    [InlineData("[1 // c\u2028, 2]", "2", Number)]
    [InlineData("/* a\n b */", " b ", Comment)]
    [InlineData("[1 / 2]", "/", Invalid)]
    // Stray punctuation
    [InlineData("]", "]", Invalid)]
    [InlineData("{a: 1]", "]", Invalid)]
    public void Token_has_the_expected_scope(string input, string token, string scope)
    {
        List<Tokenizer.Token> tokens = Tokenizer.Tokenize(input);
        string dump = string.Join('\n', tokens.Select(t => $"«{t.Text}» {t.Scopes}"));

        Assert.True(tokens.Any(t => t.Text == token && t.Scopes.Contains(scope, StringComparison.Ordinal)), dump);
    }

    [Fact]
    public void A_line_break_in_a_string_is_invalid_and_ends_it()
    {
        List<Tokenizer.Token> tokens = Tokenizer.Tokenize("['abc\n, 2]");

        Assert.DoesNotContain(tokens, t => t.Line == 2 && t.Scopes.Contains(Text, StringComparison.Ordinal));
        Assert.Contains(tokens, t => t.Line == 2 && t.Text == "2" && t.Scopes.Contains(Number, StringComparison.Ordinal));
    }
}
