// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Text;

namespace Vellum.Json5.Demo;

/// <summary>Whether a document is valid JSON5 and, when it is not, where its first error is.</summary>
/// <param name="IsValid">Whether the whole text reads as JSON5.</param>
/// <param name="CharOffset">The position of the first error in characters from the start of the text.</param>
/// <param name="Reason">What the reader found wrong there.</param>
public sealed record Json5Check(bool IsValid, int CharOffset, string Reason)
{
    /// <summary>Reads the whole text with the library's reader, which stops at the first error.</summary>
    public static Json5Check Of(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text);

        try
        {
            var reader = new Utf8Json5Reader(bytes);

            while (reader.Read())
            {
            }

            return new Json5Check(IsValid: true, CharOffset: 0, Reason: "");
        }
        catch (Json5Exception error)
        {
            // The library appends its line and byte position to the message. The window shows the location
            // from the editor's own line counting, so the suffix is cut here.
            string message = error.Message;
            int cut = message.IndexOf(" LineNumber:", StringComparison.Ordinal);
            string reason = cut >= 0 ? message[..cut] : message;

            int charOffset = Encoding.UTF8.GetCharCount(bytes.AsSpan(0, (int)error.ByteOffset));
            return new Json5Check(IsValid: false, CharOffset: charOffset, Reason: reason);
        }
    }
}
