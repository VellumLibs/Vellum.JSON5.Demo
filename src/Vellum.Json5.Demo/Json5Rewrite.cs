// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Vellum.Json5.Nodes;

namespace Vellum.Json5.Demo;

/// <summary>Loads a document into the library's node tree, comments kept, and writes it again.</summary>
public static class Json5Rewrite
{
    private static readonly Json5ReaderOptions KeepComments = new() { CommentHandling = Json5CommentHandling.Allow };

    /// <summary>Pretty JSON5: indented, end-of-line comments aligned, structures packed and wrapped at column 100.</summary>
    public static Json5WriterOptions Pretty { get; } = new() { Indented = true, AlignComments = true, WrapColumn = 100 };

    /// <summary>
    /// The text as the library writes it back. Comments are kept, each moved to the element it belongs to; values and
    /// names keep their spelling in JSON5; JSONC keeps the comments in JSON syntax; plain JSON drops them. Layout is
    /// the writer's, not the original's.
    /// </summary>
    /// <exception cref="Json5Exception">The text is not valid JSON5.</exception>
    /// <exception cref="ArgumentException">The text holds NaN or an infinity and the options ask for JSON or JSONC.</exception>
    public static string Of(string text, Json5WriterOptions options)
    {
        // A null document has no node, so nothing to hold its comments.
        return Json5Node.Parse(text, KeepComments)?.ToJson5String(options) ?? "null";
    }
}
