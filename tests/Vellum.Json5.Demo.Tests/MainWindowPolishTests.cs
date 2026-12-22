// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Search;
using Path = System.IO.Path;

namespace Vellum.Json5.Demo.Tests;

public sealed class MainWindowPolishTests : IDisposable
{
    private readonly string _folder = Path.Combine(Paths.Root, ".scratch", Guid.NewGuid().ToString("N"));

    public MainWindowPolishTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Write(string content)
    {
        string path = Path.Combine(_folder, "file.json5");
        File.WriteAllText(path, content);
        return path;
    }

    private static MainWindow Show()
    {
        var window = new MainWindow();
        window.Show();
        Dispatcher.UIThread.RunJobs();
        Editor(window).TextArea.Focus();
        return window;
    }

    private static async Task<MainWindow> Open(string path)
    {
        MainWindow window = Show();
        await window.OpenFileAsync(path);
        await window.ScanTask;
        Dispatcher.UIThread.RunJobs();
        Editor(window).TextArea.Focus();
        return window;
    }

    /// <summary>Draws a frame, which pointer and drop positions are tested against.</summary>
    private static void Render()
    {
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
    }

    private static TextEditor Editor(Window window) => window.FindControl<TextEditor>("Editor")!;

    private static MenuItem Item(Window window, string name) =>
        window.FindControl<MenuItem>(name) ?? throw new InvalidOperationException($"No menu item {name}.");

    private static void Click(Window window, string item)
    {
        Item(window, item).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    private static void Answer(Window window, string button)
    {
        Window dialog = Assert.Single(window.OwnedWindows);
        dialog.GetVisualDescendants().OfType<Button>().Single(b => (string?)b.Content == button)
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    private static Button CloseButton(Window window) => Editor(window).SearchPanel.GetVisualDescendants()
        .OfType<Button>()
        .Last(b => b is not ToggleButton && b.IsEffectivelyVisible);

    private static void Type(Window window, string text)
    {
        window.KeyTextInput(text);
        Dispatcher.UIThread.RunJobs();
    }

    private static string Text(Window window, string name) => window.FindControl<TextBlock>(name)!.Text!;

    [Fact]
    public Task Control_N_starts_an_empty_document() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(Write("{}"));

        window.KeyPressQwerty(PhysicalKey.N, RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal("", Editor(window).Text);
        Assert.Equal("Untitled - Vellum.JSON5 Demo", window.Title);
        window.Close();
    });

    [Fact]
    public Task New_asks_before_dropping_changes() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(Write("{}"));
        Type(window, "1");

        Click(window, "NewItem");
        Answer(window, "Cancel");

        Assert.Equal("1{}", Editor(window).Text);
        Click(window, "NewItem");
        Answer(window, "Don't save");
        Assert.Equal("", Editor(window).Text);
        window.Close();
    });

    [Theory]
    [InlineData("Cancel", "1{}")]
    [InlineData("Revert", "[2]")]
    public Task Revert_reads_the_file_again_once_confirmed(string answer, string expected) => HeadlessUi.Run(async () =>
    {
        string path = Write("{}");
        MainWindow window = await Open(path);
        Type(window, "1");
        File.WriteAllText(path, "[2]");

        Click(window, "RevertItem");
        Answer(window, answer);

        Assert.Equal(expected, Editor(window).Text);
        Assert.Equal(answer == "Cancel", window.Title!.StartsWith('*'));
        File.WriteAllText(path, Editor(window).Text);
        window.Close();
        Dispatcher.UIThread.RunJobs();

        if (window.IsVisible)
        {
            Answer(window, "Don't save");
        }
    });

    [Fact]
    public Task Revert_does_not_ask_when_there_is_nothing_to_lose() => HeadlessUi.Run(async () =>
    {
        string path = Write("{}");
        MainWindow window = await Open(path);
        File.WriteAllText(path, "[2]");

        Click(window, "RevertItem");

        Assert.Empty(window.OwnedWindows);
        Assert.Equal("[2]", Editor(window).Text);
        window.Close();
    });

    [Fact]
    public Task Revert_is_off_for_a_document_with_no_file() => HeadlessUi.Run(async () =>
    {
        MainWindow window = Show();

        Assert.False(Item(window, "RevertItem").IsEnabled);
        await window.OpenFileAsync(Write("{}"));
        Assert.True(Item(window, "RevertItem").IsEnabled);
        window.Close();
    });

    [Fact]
    public Task Every_sample_is_in_the_menu_and_opens_without_a_path() => HeadlessUi.Run(() =>
    {
        MainWindow window = Show();
        MenuItem[] items = Item(window, "SamplesMenu").Items.OfType<MenuItem>().ToArray();

        Assert.Equal(
            Directory.GetFiles(Paths.Samples, "*.json5").Select(Path.GetFileName).Order(StringComparer.Ordinal),
            items.Select(i => (string)i.Tag!));

        items.Single(i => (string)i.Tag! == "tour.json5").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(File.ReadAllText(Path.Combine(Paths.Samples, "tour.json5")), Editor(window).Text);
        Assert.Equal("tour.json5 - Vellum.JSON5 Demo", window.Title);
        Assert.True(Item(window, "RevertItem").IsEnabled);
        window.Close();
        return Task.CompletedTask;
    });

    [Fact]
    public Task With_no_file_argument_the_tour_is_shown() => HeadlessUi.Run(async () =>
    {
        MainWindow window = Show();

        await window.StartAsync([]);

        Assert.Equal("tour.json5 - Vellum.JSON5 Demo", window.Title);
        await window.StartAsync([Write("[]")]);
        Assert.Equal("[]", Editor(window).Text);
        window.Close();
    });

    [Fact]
    public Task A_dropped_file_opens() => HeadlessUi.Run(async () =>
    {
        MainWindow window = Show();
        IStorageFile file = (await window.StorageProvider.TryGetFileFromPathAsync(Write("[3]")))!;
        var data = new DataTransfer();
        data.Add(DataTransferItem.CreateFile(file));
        var middle = new Point(window.Width / 2, window.Height / 2);
        Render();

        window.DragDrop(middle, RawDragEventType.DragEnter, data, DragDropEffects.Copy);
        window.DragDrop(middle, RawDragEventType.DragOver, data, DragDropEffects.Copy);
        window.DragDrop(middle, RawDragEventType.Drop, data, DragDropEffects.Copy);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal("[3]", Editor(window).Text);
        window.Close();
    });

    [Fact]
    public Task Clicking_the_error_moves_the_caret_to_it() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(Write("{\n  a: 1\n  b: 2\n}"));
        TextBlock validity = window.FindControl<TextBlock>("Validity")!;
        Render();
        Point point = validity.TranslatePoint(new Point(5, validity.Bounds.Height / 2), window)!.Value;

        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(3, Editor(window).TextArea.Caret.Line);
        Assert.Equal(3, Editor(window).TextArea.Caret.Column);
        window.Close();
    });

    [Fact]
    public Task The_status_bar_follows_the_caret() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(Write("{\n}"));
        Assert.Equal("Ln 1, Col 1", Text(window, "CaretPosition"));

        Editor(window).TextArea.Caret.Offset = 3;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal("Ln 2, Col 2", Text(window, "CaretPosition"));
        window.Close();
    });

    [Fact]
    public Task The_edit_menu_edits_and_finds() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(Write("{}"));
        Type(window, "1");

        Click(window, "UndoItem");
        Assert.Equal("{}", Editor(window).Text);
        Click(window, "RedoItem");
        Assert.Equal("1{}", Editor(window).Text);

        Editor(window).Select(0, 1);
        Click(window, "CutItem");
        Assert.Equal("{}", Editor(window).Text);
        Editor(window).TextArea.Caret.Offset = 2;
        Click(window, "PasteItem");
        Assert.Equal("{}1", Editor(window).Text);

        Click(window, "FindItem");
        Assert.True(Editor(window).SearchPanel.IsOpened);
        window.Close();
        Answer(window, "Don't save");
    });

    [Fact]
    public Task The_search_box_takes_the_typing_and_closes_with_escape() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(Write("{}"));

        Click(window, "FindItem");
        Type(window, "x");

        Assert.Equal("{}", Editor(window).Text);
        window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        Dispatcher.UIThread.RunJobs();
        Assert.False(Editor(window).SearchPanel.IsOpened);
        window.Close();
    });

    [Fact]
    public Task The_search_box_can_be_closed_in_the_narrowest_window() => HeadlessUi.Run(async () =>
    {
        MainWindow window = await Open(Write("{}"));
        window.Width = window.MinWidth;

        Click(window, "FindItem");
        Render();

        Button close = CloseButton(window);
        Point left = close.TranslatePoint(default, window)!.Value;
        Assert.InRange(left.X, 0, window.ClientSize.Width - close.Bounds.Width);
        window.Close();
    });

    // Neither of these focuses the text first, as nobody has when the app has just started.
    [Fact]
    public Task The_close_button_of_the_search_box_works_right_after_the_start() => HeadlessUi.Run(async () =>
    {
        var window = new MainWindow();
        window.Show();
        await window.StartAsync([]);
        Render();

        Click(window, "FindItem");
        Render();
        Button close = CloseButton(window);
        Point middle = close.TranslatePoint(new Point(close.Bounds.Width / 2, close.Bounds.Height / 2), window)!.Value;
        window.MouseMove(middle);
        window.MouseDown(middle, MouseButton.Left);
        window.MouseUp(middle, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        Assert.False(Editor(window).SearchPanel.IsOpened);
        window.Close();
    });

    [Fact]
    public Task Control_F_finds_right_after_the_start() => HeadlessUi.Run(async () =>
    {
        var window = new MainWindow();
        window.Show();
        await window.StartAsync([]);
        Render();

        window.KeyPressQwerty(PhysicalKey.F, RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();

        Assert.True(Editor(window).SearchPanel.IsOpened);
        window.Close();
    });

    [Fact]
    public Task About_names_the_library_version_and_the_licenses() => HeadlessUi.Run(() =>
    {
        MainWindow window = Show();

        Click(window, "AboutItem");

        Window dialog = Assert.Single(window.OwnedWindows);
        string message = dialog.GetVisualDescendants().OfType<TextBlock>().First().Text!;
        Assert.Contains("Vellum.Json5 2.1.0", message);
        Assert.Contains("MIT", message);
        Assert.Contains("packages/LICENSE.md", message);
        dialog.Close();
        window.Close();
        return Task.CompletedTask;
    });
}
