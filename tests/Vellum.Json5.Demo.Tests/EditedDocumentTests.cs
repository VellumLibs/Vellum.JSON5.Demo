// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public class EditedDocumentTests
{
    /// <summary>What a listener, such as the window's title, last saw.</summary>
    private static (EditedDocument, Func<bool>) Watch(string text)
    {
        var edited = new EditedDocument(text);
        bool shown = edited.IsModified;
        edited.ModifiedChanged += (_, _) => shown = edited.IsModified;

        return (edited, () => shown);
    }

    [Fact]
    public void A_listener_sees_the_change_and_then_its_undo()
    {
        var (edited, shown) = Watch("{}");
        Assert.False(shown());

        edited.Document.Insert(1, " ");
        Assert.True(shown());

        edited.Document.UndoStack.Undo();
        Assert.False(shown());

        edited.Document.UndoStack.Redo();
        Assert.True(shown());
    }

    [Fact]
    public void Text_put_back_by_hand_is_not_modified()
    {
        var (edited, shown) = Watch("{}");

        edited.Document.Insert(1, " ");
        edited.Document.Remove(1, 1);
        Assert.False(shown());

        edited.Document.Replace(0, 1, "[");
        Assert.True(shown());

        edited.Document.Replace(0, 1, "{");
        Assert.False(shown());
    }

    [Fact]
    public void A_listener_sees_saving_and_then_undoing_past_the_save()
    {
        var (edited, shown) = Watch("{}");
        edited.Document.Insert(1, " ");

        edited.MarkSaved();
        Assert.False(shown());

        edited.Document.UndoStack.Undo();
        Assert.True(shown());
    }
}
