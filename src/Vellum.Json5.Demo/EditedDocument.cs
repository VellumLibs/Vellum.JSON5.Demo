// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using AvaloniaEdit.Document;

namespace Vellum.Json5.Demo;

/// <summary>The text being edited, and whether it differs from what was last saved.</summary>
public sealed class EditedDocument
{
    // Null for text that has never been saved, such as a merge result: it counts as modified until saved.
    private string? _saved;

    public EditedDocument(string text, bool saved = true)
    {
        _saved = saved ? text : null;
        Document = new TextDocument(text);
        Document.TextChanged += (_, _) => ModifiedChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raised when <see cref="IsModified"/> may have changed.</summary>
    public event EventHandler? ModifiedChanged;

    public TextDocument Document { get; }

    // Compares the text, not the undo history: a change typed back by hand is no change.
    // The lengths differ after most edits, which spares building the whole text.
    public bool IsModified => _saved is null || Document.TextLength != _saved.Length || Document.Text != _saved;

    public void MarkSaved()
    {
        _saved = Document.Text;
        ModifiedChanged?.Invoke(this, EventArgs.Empty);
    }
}
