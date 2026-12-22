// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Avalonia.Controls;
using Avalonia.Threading;
using AvaloniaEdit;
using Path = System.IO.Path;

namespace Vellum.Json5.Demo.Tests;

public sealed class ValidityTests : IDisposable
{
    private readonly string _folder = Path.Combine(Paths.Root, ".scratch", Guid.NewGuid().ToString("N"));

    public ValidityTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public Task The_status_bar_gives_the_location_of_the_first_error_and_follows_the_text() => HeadlessUi.Run(async () =>
    {
        string path = Path.Combine(_folder, "file.json5");
        File.WriteAllText(path, "[1,\n2 3]");

        var window = new MainWindow();
        window.Show();
        await window.OpenFileAsync(path);
        await window.ScanTask;
        Dispatcher.UIThread.RunJobs();

        TextBlock validity = window.FindControl<TextBlock>("Validity")!;
        Assert.Equal("Line 2, column 3: A comma is missing. Add ',' after '2'.", validity.Text);

        TextEditor editor = window.FindControl<TextEditor>("Editor")!;
        editor.Document.Text = "[1, 2]";
        await window.ScanTask;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Valid JSON5", validity.Text);

        window.Close();
    });
}
