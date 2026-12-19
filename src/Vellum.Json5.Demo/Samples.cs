// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Reflection;

namespace Vellum.Json5.Demo;

/// <summary>The sample files built into the app, so they are there however it is run.</summary>
public static class Samples
{
    private const string Prefix = "samples/";

    private static readonly Assembly App = typeof(Samples).Assembly;

    public static IReadOnlyList<string> Names { get; } = App.GetManifestResourceNames()
        .Where(name => name.StartsWith(Prefix, StringComparison.Ordinal))
        .Select(name => name[Prefix.Length..])
        .Order(StringComparer.Ordinal)
        .ToArray();

    public static Json5File Load(string name)
    {
        using Stream stream = App.GetManifestResourceStream(Prefix + name)
            ?? throw new ArgumentException($"No sample named {name}.", nameof(name));
        var bytes = new MemoryStream();
        stream.CopyTo(bytes);

        return Json5File.Decode(bytes.ToArray());
    }
}
