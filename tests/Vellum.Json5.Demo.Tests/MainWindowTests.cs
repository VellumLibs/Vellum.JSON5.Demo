// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit;
using Path = System.IO.Path;

namespace Vellum.Json5.Demo.Tests;

public sealed class MainWindowTests : IDisposable
{
    private readonly string _folder = Path.Combine(Paths.Root, ".scratch", Guid.NewGuid().ToString("N"));

    public MainWindowTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Write(string content)
    {
        string path = Path.Combine(_folder, "file.json5");
        File.WriteAllText(path, content);
        return path;
    }

    private static async Task<(MainWindow Window, TextEditor Editor)> Open(string path)
    {
        var window = new MainWindow();
        window.Show();
        await window.OpenFileAsync(path);
        Dispatcher.UIThread.RunJobs();

        TextEditor editor = window.FindControl<TextEditor>("Editor")!;
        editor.TextArea.Focus();
        return (window, editor);
    }

    private static void Press(Window window, PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        window.KeyPressQwerty(key, modifiers);
        window.KeyReleaseQwerty(key, modifiers);
        Dispatcher.UIThread.RunJobs();
    }

    private static void Type(Window window, string text)
    {
        window.KeyTextInput(text);
        Dispatcher.UIThread.RunJobs();
    }

    private static void AssertModified(MainWindow window, bool modified)
    {
        Assert.Equal(modified, window.Title!.StartsWith('*'));
        Assert.Equal(
            modified ? Brushes.Gold : Brushes.LimeGreen,
            window.FindControl<Ellipse>("SaveState")!.Fill);
    }

    /// <summary>How many different colors the text of a line is drawn in.</summary>
    private static int Colors(TextEditor editor, int lineNumber)
    {
        editor.TextArea.TextView.EnsureVisualLines();

        return editor.TextArea.TextView.GetVisualLine(lineNumber)!.Elements
            .Select(e => (e.TextRunProperties.ForegroundBrush as ISolidColorBrush)?.Color)
            .Distinct()
            .Count();
    }

    [Fact]
    public Task A_file_is_highlighted_when_it_opens() => HeadlessUi.Run(async () =>
    {
        var (window, editor) = await Open(Path.Combine(Paths.Samples, "tour.json5"));

        // Tokens come from a background thread. Line 6 holds a name, punctuation and a string.
        var waited = Stopwatch.StartNew();

        while (Colors(editor, 6) < 3 && waited.Elapsed < TimeSpan.FromSeconds(10))
        {
            await Task.Delay(20, TestContext.Current.CancellationToken);
            Dispatcher.UIThread.RunJobs();
        }

        Assert.True(Colors(editor, 6) >= 3);
        window.Close();
    });

    [Fact]
    public Task The_comparison_shows_the_original_beside_its_round_trip() => HeadlessUi.Run(async () =>
    {
        var (window, editor) = await Open(Write("{ a /* why */ : 0x10 }"));

        CompareWindow compare = (await window.CompareWithOriginalAsync())!;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal("{ a /* why */ : 0x10 }", compare.FindControl<TextEditor>("Original")!.Text);
        Assert.Equal("{\n  /* why */\n  a: 0x10\n}", compare.FindControl<TextEditor>("RoundTrip")!.Text);
        Assert.Equal("{ a /* why */ : 0x10 }", editor.Text);
        compare.Close();
        window.Close();
    });

    [Fact]
    public Task Invalid_text_is_not_compared() => HeadlessUi.Run(async () =>
    {
        var (window, _) = await Open(Write("{a:"));

        Task<CompareWindow?> comparing = window.CompareWithOriginalAsync();
        Dispatcher.UIThread.RunJobs();

        Window dialog = Assert.Single(window.OwnedWindows);
        dialog.Close();
        Assert.Null(await comparing);
        window.Close();
    });

    [Fact]
    public Task Export_writes_the_json_and_its_comment_file() => HeadlessUi.Run(async () =>
    {
        var (window, editor) = await Open(Write("// head\n{ a: 1 }"));
        string json = Path.Combine(_folder, "out.json");

        Assert.True(await window.ExportCommentsAsync(json));

        Assert.Equal("{\n  \"a\": 1\n}", File.ReadAllText(json));
        Assert.Contains("\"text\": \" head\"", File.ReadAllText(Path.Combine(_folder, "out.comments.json")));
        Assert.Equal("// head\n{ a: 1 }", editor.Text);
        AssertModified(window, false);
        window.Close();
    });

    [Fact]
    public Task A_merge_opens_as_a_new_unsaved_document() => HeadlessUi.Run(async () =>
    {
        var (window, editor) = await Open(Write("// head\n{ a: 1 }"));
        string json = Path.Combine(_folder, "out.json");
        await window.ExportCommentsAsync(json);

        Assert.True(await window.MergeCommentsAsync(json, Path.Combine(_folder, "out.comments.json")));
        Dispatcher.UIThread.RunJobs();

        editor = window.FindControl<TextEditor>("Editor")!;
        Assert.Equal("// head\n{\n  a: 1\n}", editor.Text);
        Assert.StartsWith("* Untitled", window.Title);
        AssertModified(window, true);
        Assert.Equal("Merged: every comment placed.", window.FindControl<TextBlock>("Status")!.Text);

        // Never saved, so closing asks first.
        window.Close();
        Dispatcher.UIThread.RunJobs();
        Window dialog = Assert.Single(window.OwnedWindows);
        dialog.GetVisualDescendants().OfType<Button>().Single(b => (string?)b.Content == "Don't save")
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        Assert.False(window.IsVisible);
    });

    [Fact]
    public Task Comments_not_placed_by_a_merge_are_listed() => HeadlessUi.Run(async () =>
    {
        var (window, _) = await Open(Write("{ a: 1, // one\n b: 2, // two\n }"));
        string json = Path.Combine(_folder, "out.json");
        await window.ExportCommentsAsync(json);
        File.WriteAllText(json, """{"a":1}""");

        Task<bool> merging = window.MergeCommentsAsync(json, Path.Combine(_folder, "out.comments.json"));
        Dispatcher.UIThread.RunJobs();

        Window dialog = Assert.Single(window.OwnedWindows);
        string message = dialog.GetVisualDescendants().OfType<TextBlock>().First().Text!;
        Assert.Contains("1 comment was not placed", message);
        Assert.Contains("$.b, after: // two", message);
        dialog.Close();
        Assert.True(await merging);
        Assert.Equal("{\n  a: 1 // one\n}", window.FindControl<TextEditor>("Editor")!.Text);
    });

    [Fact]
    public Task A_merge_that_cannot_read_its_files_says_so_and_keeps_the_document() => HeadlessUi.Run(async () =>
    {
        var (window, editor) = await Open(Write("{}"));

        Task<bool> merging = window.MergeCommentsAsync(Path.Combine(_folder, "missing.json"), Path.Combine(_folder, "missing.comments.json"));
        Dispatcher.UIThread.RunJobs();

        Assert.Single(window.OwnedWindows).Close();
        Assert.False(await merging);
        Assert.Equal("{}", editor.Text);
        window.Close();
    });

    [Fact]
    public Task The_modified_mark_follows_the_text() => HeadlessUi.Run(async () =>
    {
        var (window, editor) = await Open(Write("{}"));
        AssertModified(window, false);

        Type(window, " ");
        AssertModified(window, true);

        Press(window, PhysicalKey.Backspace);
        AssertModified(window, false);

        Type(window, "x");
        Press(window, PhysicalKey.Z, RawInputModifiers.Control);
        AssertModified(window, false);
        Assert.Equal("{}", editor.Text);

        window.Close();
        Assert.False(window.IsVisible);
    });

    [Fact]
    public Task Control_S_saves_the_typed_text() => HeadlessUi.Run(async () =>
    {
        string path = Write("{}");
        var (window, _) = await Open(path);

        Type(window, "1");
        Press(window, PhysicalKey.S, RawInputModifiers.Control);

        Assert.Equal("1{}", File.ReadAllText(path));
        AssertModified(window, false);
        window.Close();
    });

    [Theory]
    [InlineData("Cancel", true, "{}")]
    [InlineData("Don't save", false, "{}")]
    [InlineData("Save", false, "1{}")]
    public Task Closing_with_changes_asks_first(string answer, bool staysOpen, string saved) => HeadlessUi.Run(async () =>
    {
        string path = Write("{}");
        var (window, _) = await Open(path);
        Type(window, "1");

        window.Close();
        Dispatcher.UIThread.RunJobs();

        Window dialog = Assert.Single(window.OwnedWindows);
        Button button = dialog.GetVisualDescendants().OfType<Button>().Single(b => (string?)b.Content == answer);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(staysOpen, window.IsVisible);
        Assert.Equal(saved, File.ReadAllText(path));
    });
}
