// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using TextMateSharp.Grammars;
using TextMateSharp.Internal.Grammars.Reader;
using TextMateSharp.Internal.Types;
using TextMateSharp.Registry;
using TextMateSharp.Themes;

namespace Vellum.Json5.Demo;

/// <summary>Serves the embedded JSON5 grammar, with the themes that ship with TextMateSharp.</summary>
public sealed class Json5GrammarOptions : IRegistryOptions
{
    public const string ScopeName = "source.vellum.json5";

    private readonly RegistryOptions _themes = new(ThemeName.DarkPlus);

    public IRawGrammar? GetGrammar(string scopeName)
    {
        if (scopeName != ScopeName)
        {
            return null;
        }

        Stream stream = typeof(Json5GrammarOptions).Assembly.GetManifestResourceStream("vellum-json5.tmLanguage.json")
            ?? throw new InvalidOperationException("The embedded grammar is missing.");
        using var reader = new StreamReader(stream);
        return GrammarReader.ReadGrammarSync(reader);
    }

    public ICollection<string>? GetInjections(string scopeName) => null;

    public IRawTheme GetTheme(string scopeName) => _themes.GetTheme(scopeName);

    public IRawTheme GetDefaultTheme() => _themes.GetDefaultTheme();
}
