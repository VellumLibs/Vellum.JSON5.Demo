// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Vellum.Json5.Demo;

internal enum SaveChoice
{
    Cancel,
    Save,
    Discard,
}

/// <summary>The message boxes the app needs; Avalonia has none built in.</summary>
internal static class Dialog
{
    public static Task TellAsync(Window owner, string message) =>
        ShowAsync(owner, message, ("OK", SaveChoice.Cancel));

    public static Task<SaveChoice> AskToSaveAsync(Window owner) => ShowAsync(
        owner,
        "Save the changes first?",
        ("Save", SaveChoice.Save),
        ("Don't save", SaveChoice.Discard),
        ("Cancel", SaveChoice.Cancel));

    public static async Task<bool> AskToRevertAsync(Window owner) => await ShowAsync(
        owner,
        "Discard the changes and read the file again?",
        ("Revert", SaveChoice.Discard),
        ("Cancel", SaveChoice.Cancel)) == SaveChoice.Discard;

    private static Task<SaveChoice> ShowAsync(Window owner, string message, params (string Text, SaveChoice Choice)[] buttons)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8,
        };
        var window = new Window
        {
            Title = "Vellum.JSON5 Demo",
            Icon = owner.Icon,
            Width = 420,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(16),
                Spacing = 16,
                Children = { new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }, row },
            },
        };

        foreach ((string text, SaveChoice choice) in buttons)
        {
            var button = new Button { Content = text, IsCancel = choice == SaveChoice.Cancel };
            button.Click += (_, _) => window.Close(choice);
            row.Children.Add(button);
        }

        // Closing the box without a button gives the default value, Cancel.
        return window.ShowDialog<SaveChoice>(owner);
    }
}
