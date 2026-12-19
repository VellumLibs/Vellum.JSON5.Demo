// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.TextMate;

namespace Vellum.Json5.Demo;

/// <summary>The original text beside the library's round trip of it, both read-only, to judge where comments went.</summary>
public sealed class CompareWindow : Window
{
    public CompareWindow(string original, string roundTrip)
    {
        Title = "Vellum.JSON5 Demo: original and round trip";
        Width = 1100;
        Height = 650;

        // Built in code, so the window needs a name scope of its own for FindControl to find the two editors.
        var names = new NameScope();
        NameScope.SetNameScope(this, names);

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,4,*"), RowDefinitions = new RowDefinitions("Auto,*") };
        AddPane(grid, names, 0, "Original", "Original", original);
        AddPane(grid, names, 2, "RoundTrip", "Round trip: loaded with comments, written as indented JSON5", roundTrip);

        var splitter = new GridSplitter { Background = Brushes.Gray, ResizeDirection = GridResizeDirection.Columns };
        Grid.SetColumn(splitter, 1);
        Grid.SetRowSpan(splitter, 2);
        grid.Children.Add(splitter);

        Content = grid;
    }

    private static void AddPane(Grid grid, NameScope names, int column, string name, string heading, string text)
    {
        var label = new TextBlock { Text = heading, Margin = new Thickness(10, 5), FontWeight = FontWeight.SemiBold };
        Grid.SetColumn(label, column);
        grid.Children.Add(label);

        var editor = new TextEditor
        {
            Name = name,
            Text = text,
            IsReadOnly = true,
            ShowLineNumbers = true,
            FontFamily = new FontFamily("Cascadia Mono,Consolas,Menlo,monospace"),
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalAlignment = VerticalAlignment.Stretch,
        };
        editor.InstallTextMate(new Json5GrammarOptions()).SetGrammar(Json5GrammarOptions.ScopeName);
        names.Register(name, editor);
        Grid.SetColumn(editor, column);
        Grid.SetRow(editor, 1);
        grid.Children.Add(editor);
    }
}
