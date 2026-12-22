// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Text;

namespace Vellum.Json5.Demo;

/// <summary>One syntax error placed in the editor's text, in characters (the library counts bytes).</summary>
/// <param name="Message">What is wrong and how to fix it.</param>
/// <param name="CharOffset">Where the offending text starts, in characters from the start of the text.</param>
/// <param name="CharLength">How long it is, for underlining; zero at the end of the text.</param>
/// <param name="FixOffset">Where the change goes, in characters.</param>
public sealed record Json5Problem(string Message, int CharOffset, int CharLength, int FixOffset);

/// <summary>Every syntax error in a text, found in one pass by the library's scanner.</summary>
public sealed class Json5Problems
{
    public static Json5Problems None { get; } = new([], isTruncated: false);

    private Json5Problems(IReadOnlyList<Json5Problem> list, bool isTruncated)
    {
        List = list;
        IsTruncated = isTruncated;
    }

    public IReadOnlyList<Json5Problem> List { get; }

    /// <summary>Whether there are more errors than the scan reports.</summary>
    public bool IsTruncated { get; }

    public bool IsValid => List.Count == 0;

    /// <summary>Scans the text. Safe to call from any thread: nothing is shared.</summary>
    public static Json5Problems Of(string text, CancellationToken cancel)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        Json5ScanResult result = Json5Scanner.Scan(bytes);

        if (result.IsValid)
        {
            return None;
        }

        // The errors come in text order, so the byte-to-character count only ever moves forward.
        var list = new List<Json5Problem>(result.Diagnostics.Count);
        var counter = new CharCounter(bytes);

        foreach (Json5Diagnostic diagnostic in result.Diagnostics)
        {
            cancel.ThrowIfCancellationRequested();
            int start = counter.At(diagnostic.Position.ByteOffset);
            int end = counter.At(diagnostic.Position.ByteOffset + diagnostic.Length);
            int fix = counter.At(diagnostic.FixPosition.ByteOffset);
            list.Add(new Json5Problem(diagnostic.Message, start, end - start, fix));
        }

        return new Json5Problems(list, result.IsTruncated);
    }

    // Counts characters from the last answer on, falling back to the start when asked for something earlier (a fix
    // position can come before the error it belongs to).
    private struct CharCounter(byte[] bytes)
    {
        private long _byte;
        private int _chars;

        public int At(long byteOffset)
        {
            if (byteOffset < _byte)
            {
                _byte = 0;
                _chars = 0;
            }

            int length = (int)Math.Min(byteOffset, bytes.Length) - (int)_byte;
            _chars += Encoding.UTF8.GetCharCount(bytes.AsSpan((int)_byte, length));
            _byte += length;
            return _chars;
        }
    }
}
