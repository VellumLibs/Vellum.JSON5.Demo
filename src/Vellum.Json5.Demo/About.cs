// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Reflection;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace Vellum.Json5.Demo;

/// <summary>What Help shows: the versions, the licenses and the library's manual.</summary>
internal static class About
{
    public static string Text =>
        $"""
        Vellum.JSON5 Demo {VersionOf(typeof(About))}
        Library: Vellum.Json5 {VersionOf(typeof(Utf8Json5Reader))}

        The demo is MIT licensed: see LICENSE.md.
        The library is not open source: see packages/LICENSE.md.
        Other components: see THIRD-PARTY-NOTICES.md.
        """;

    public static async Task OpenManualAsync(Window owner)
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "docs");
        string? manual = Directory.Exists(folder) ? Directory.EnumerateFiles(folder, "*Manual.pdf").OrderDescending().FirstOrDefault() : null;

        if (manual is null || !await owner.Launcher.LaunchFileInfoAsync(new FileInfo(manual)))
        {
            await Dialog.TellAsync(owner, $"Could not open the manual in {folder}.");
        }
    }

    // The part after '+' names the commit, which means nothing to a user.
    private static string VersionOf(Type type) =>
        type.Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
}
