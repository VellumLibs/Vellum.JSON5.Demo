// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Avalonia.Controls;
using Avalonia.Threading;
using AvaloniaEdit;

namespace Vellum.Json5.Demo.Tests;

/// <summary>The list of errors under the editor, the underlines in it, and the jump from one to the other.</summary>
public sealed class ProblemListTests
{
    private const string FourErrors = "{\n  a: 1,\n  b: [1 2],\n  c: 'x,\n  d: undefined,\n  e: 03,\n}";

    private static async Task<MainWindow> Open(string text)
    {
        var window = new MainWindow { ScanDelay = TimeSpan.Zero };
        window.Show();
        TextEditor editor = Editor(window);
        editor.Document.Text = text;
        await window.ScanTask;
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static TextEditor Editor(Window window) => window.FindControl<TextEditor>("Editor")!;

    private static ListBox List(Window window) => window.FindControl<ListBox>("Problems")!;

    private static IReadOnlyList<(int Offset, int Length)> Underlines(Window window) =>
        ((ProblemUnderline)Editor(window).TextArea.TextView.BackgroundRenderers.Single(r => r is ProblemUnderline)).Ranges.ToList();

    [Fact]
    public Task Every_error_is_listed_with_its_line_and_column() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(FourErrors);

        var items = List(window).ItemsSource!.Cast<string>().ToList();
        Assert.True(window.FindControl<Border>("ProblemPanel")!.IsVisible);
        Assert.Equal(4, items.Count);
        Assert.StartsWith("Line 3, column 9: A comma is missing", items[0]);
        Assert.StartsWith("Line 5, column 6: The text 'undefined'", items[2]);
        window.Close();
    });

    [Fact]
    public Task Each_error_is_underlined_in_the_editor() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(FourErrors);

        var lines = Underlines(window).Select(u => Editor(window).Document.GetLocation(u.Offset).Line).ToList();
        Assert.Equal([3, 4, 5, 6], lines);
        Assert.All(Underlines(window), u => Assert.True(u.Length > 0));
        window.Close();
    });

    [Fact]
    public Task An_underline_follows_the_text_when_it_is_edited_before_the_scan_runs() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open("[1 2]");
        (int offset, _) = Underlines(window).Single();

        Editor(window).Document.Insert(0, "  ");

        Assert.Equal(offset + 2, Underlines(window).Single().Offset);
        await window.ScanTask;
        window.Close();
    });

    [Fact]
    public Task Selecting_an_error_moves_the_caret_to_it() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(FourErrors);

        List(window).SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(4, Editor(window).TextArea.Caret.Line);
        Assert.Equal(9, Editor(window).TextArea.Caret.Column);
        window.Close();
    });

    [Fact]
    public Task Fixing_the_text_clears_the_list_and_the_underlines() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(FourErrors);

        Editor(window).Document.Text = "{a: 1, b: 2, c: 3}";
        await window.ScanTask;
        Dispatcher.UIThread.RunJobs();

        Assert.False(window.FindControl<Border>("ProblemPanel")!.IsVisible);
        Assert.Empty(Underlines(window));
        Assert.Equal("Valid JSON5", window.FindControl<TextBlock>("Validity")!.Text);
        window.Close();
    });

    // A result for text that has since changed would put its underlines in the wrong places.
    [Fact]
    public Task A_scan_of_older_text_is_dropped_when_the_text_changed_again() => HeadlessUi.Run(async () =>
    {
        var window = new MainWindow { ScanDelay = TimeSpan.FromMilliseconds(50) };
        window.Show();
        Editor(window).Document.Text = "[1 2]";
        Task first = window.ScanTask;
        Editor(window).Document.Text = "[1, 2]";
        await first;
        await window.ScanTask;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal("Valid JSON5", window.FindControl<TextBlock>("Validity")!.Text);
        Assert.Empty(Underlines(window));
        window.Close();
    });

    [Fact]
    public Task The_status_bar_counts_the_other_errors() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(FourErrors);

        Assert.EndsWith("(+3 more)", window.FindControl<TextBlock>("Validity")!.Text);
        window.Close();
    });
}

public sealed class ProblemUnderlineTests
{
    // An error found at the end of a line (a string with no closing quote) would underline nothing visible.
    [Fact]
    public Task An_error_at_a_line_break_underlines_the_character_before_it() => HeadlessUi.Run(async () =>
    {
        var window = new MainWindow { ScanDelay = TimeSpan.Zero };
        window.Show();
        window.FindControl<TextEditor>("Editor")!.Document.Text = "[\n  'x,\n  1]";
        await window.ScanTask;

        var underline = (ProblemUnderline)window.FindControl<TextEditor>("Editor")!.TextArea.TextView
            .BackgroundRenderers.Single(r => r is ProblemUnderline);
        string text = window.FindControl<TextEditor>("Editor")!.Document.Text;

        Assert.All(underline.Ranges, r => Assert.True(text.Substring(r.Offset, r.Length).IndexOfAny(['\n', '\r']) < 0));
        Assert.NotEmpty(underline.Ranges);
        window.Close();
    });
}
