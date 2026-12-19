// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Text;

namespace Vellum.Json5.Demo;

/// <summary>A UTF-8 file as the editor sees it: its text, and whether it starts with a byte order mark.</summary>
public sealed record Json5File(string Text, bool HasByteOrderMark)
{
    private static readonly UTF8Encoding Strict = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    /// <exception cref="DecoderFallbackException">The file is not UTF-8.</exception>
    public static Json5File Load(string path) => Decode(File.ReadAllBytes(path));

    /// <exception cref="DecoderFallbackException">The bytes are not UTF-8.</exception>
    public static Json5File Decode(ReadOnlySpan<byte> bytes)
    {
        bool hasMark = bytes.StartsWith(Encoding.UTF8.Preamble);

        return new Json5File(Strict.GetString(hasMark ? bytes[Encoding.UTF8.Preamble.Length..] : bytes), hasMark);
    }

    /// <summary>Writes <paramref name="text"/> as it is, keeping this file's byte order mark.</summary>
    public void Save(string path, string text)
    {
        byte[] mark = HasByteOrderMark ? Encoding.UTF8.GetPreamble() : [];

        // Write beside the target and then replace it, so a failed save cannot truncate the original.
        string temporary = $"{path}.{Guid.NewGuid():N}.tmp";

        try
        {
            File.WriteAllBytes(temporary, [.. mark, .. Strict.GetBytes(text)]);
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
