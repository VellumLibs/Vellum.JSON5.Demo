// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Text;
using Avalonia.Controls;
using Ellipse = Avalonia.Controls.Shapes.Ellipse;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.TextMate;

namespace Vellum.Json5.Demo;

public sealed partial class MainWindow : Window
{
    private static readonly FilePickerFileType[] FileTypes =
    [
        new("JSON5 and JSON") { Patterns = ["*.json5", "*.json"] },
        FilePickerFileTypes.All,
    ];

    private static readonly FilePickerFileType[] JsonTypes =
    [
        new("JSON") { Patterns = ["*.json"] },
        FilePickerFileTypes.All,
    ];

    private const string StartSample = "tour.json5";

    private readonly TextEditor _editor;
    private readonly TextBlock _status;
    private readonly TextBlock _validity;
    private readonly Ellipse _saveState;
    private readonly TextBlock _position;
    private EditedDocument _edited = null!;
    private string? _sample;
    private readonly ListBox _problemList;
    private readonly Border _problemPanel;
    private ProblemUnderline _underline = null!;
    private Json5Problems _problems = Json5Problems.None;
    private CancellationTokenSource? _scanCancel;
    private Json5File _file = new("", HasByteOrderMark: false);
    private string? _path;
    private bool _closeConfirmed;

    public MainWindow()
    {
        InitializeComponent();
        _editor = this.FindControl<TextEditor>("Editor")!;
        _status = this.FindControl<TextBlock>("Status")!;
        _validity = this.FindControl<TextBlock>("Validity")!;

        _saveState = this.FindControl<Ellipse>("SaveState")!;
        _problemList = this.FindControl<ListBox>("Problems")!;
        _problemPanel = this.FindControl<Border>("ProblemPanel")!;
        _problemList.SelectionChanged += (_, _) => GoToSelectedProblem(focusEditor: false);
        _problemList.Tapped += (_, _) => GoToSelectedProblem(focusEditor: true);

        var options = new Json5GrammarOptions();
        _editor.InstallTextMate(options).SetGrammar(Json5GrammarOptions.ScopeName);

        _position = this.FindControl<TextBlock>("CaretPosition")!;
        _editor.TextArea.Caret.PositionChanged += (_, _) => UpdatePosition();
        _validity.PointerPressed += (_, _) => GoToError();
        AddSamples();

        // Without this nothing has the focus at the start, and the editor's keys, such as Ctrl+F, do nothing.
        Opened += (_, _) => _editor.TextArea.Focus();

        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragOverEvent, OnDragOver, handledEventsToo: true);
        AddHandler(DragDrop.DropEvent, OnDrop, handledEventsToo: true);

        Show(_file, path: null);
    }

    /// <summary>Opens the file named on the command line, or else the tour of the syntax.</summary>
    public async Task StartAsync(IReadOnlyList<string> args)
    {
        if (args is [var path, ..])
        {
            await OpenFileAsync(path);
        }
        else
        {
            ShowSample(StartSample);
        }
    }

    // A sample has no file of its own, so saving it asks where to put it.
    private void ShowSample(string name) => Show(Samples.Load(name), path: null, sample: name);

    public async Task OpenFileAsync(string path)
    {
        try
        {
            Show(Json5File.Load(path), Path.GetFullPath(path));
        }
        catch (DecoderFallbackException)
        {
            await Dialog.TellAsync(this, $"{path} is not a UTF-8 file, so it was not opened.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            await Dialog.TellAsync(this, $"Could not open {path}: {ex.Message}");
        }
    }

    // A document that was never saved (saved: false) counts as modified until it is.
    private void Show(Json5File file, string? path, bool saved = true, string? sample = null)
    {
        _sample = sample;
        _file = file;
        _path = path;

        // A new document starts with an empty undo history, so Undo cannot bring back the previous file.
        _edited = new EditedDocument(file.Text, saved);
        _edited.ModifiedChanged += (_, _) => UpdateTitle();
        _edited.Document.TextChanged += (_, _) => ScheduleScan(ScanDelay);
        _editor.TextArea.TextView.BackgroundRenderers.Remove(_underline);
        _underline = new ProblemUnderline(_edited.Document);
        _editor.TextArea.TextView.BackgroundRenderers.Add(_underline);
        _editor.Document = _edited.Document;
        UpdateTitle();
        ScheduleScan(TimeSpan.Zero);
        UpdatePosition();

        // HACK: AvaloniaEdit.TextMate colors on a background thread and repaints only lines it already knows are
        // on screen. Colors that are ready before the new text is laid out are never drawn, so draw again once
        // layout is done. The proper fix belongs in the package.
        Avalonia.Threading.Dispatcher.UIThread.Post(
            _editor.TextArea.TextView.Redraw,
            Avalonia.Threading.DispatcherPriority.Background);
    }

    /// <summary>How long the text must rest before it is scanned again, so typing is never held up.</summary>
    public TimeSpan ScanDelay { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>The latest scan, finished when its result is shown (or dropped because the text changed again).</summary>
    public Task ScanTask { get; private set; } = Task.CompletedTask;

    // Each edit cancels the scan before it. The scan runs off the UI thread on a copy of the text, and its result is
    // shown only if the text has not changed since, because its positions would be wrong otherwise.
    private void ScheduleScan(TimeSpan delay)
    {
        _scanCancel?.Cancel();
        _scanCancel = new CancellationTokenSource();
        ScanTask = ScanAsync(delay, _scanCancel.Token);
    }

    private async Task ScanAsync(TimeSpan delay, CancellationToken cancel)
    {
        try
        {
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, cancel);
            }

            string text = _editor.Document.Text;
            Json5Problems problems = await Task.Run(() => Json5Problems.Of(text, cancel), cancel);
            cancel.ThrowIfCancellationRequested();
            ShowProblems(problems);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void ShowProblems(Json5Problems problems)
    {
        _problems = problems;
        _underline.Set(problems.List);
        _editor.TextArea.TextView.InvalidateLayer(_underline.Layer);

        if (problems.IsValid)
        {
            _problemPanel.IsVisible = false;
            _problemList.ItemsSource = null;
            _validity.Cursor = Cursor.Default;
            _validity.Text = "Valid JSON5";
            return;
        }

        _problemPanel.IsVisible = true;
        _problemList.ItemsSource = problems.List.Select(p => $"Line {LineOf(p)}, column {ColumnOf(p)}: {p.Message}").ToList();
        _validity.Cursor = new Cursor(StandardCursorType.Hand);

        string more = problems.IsTruncated ? $" (first {problems.List.Count} errors shown)"
            : problems.List.Count > 1 ? $" (+{problems.List.Count - 1} more)" : "";
        _validity.Text = $"Line {LineOf(problems.List[0])}, column {ColumnOf(problems.List[0])}: {problems.List[0].Message}{more}";
    }

    private int LineOf(Json5Problem problem) => _editor.Document.GetLocation(problem.CharOffset).Line;

    private int ColumnOf(Json5Problem problem) => _editor.Document.GetLocation(problem.CharOffset).Column;

    private void UpdateTitle()
    {
        string name = _path is null ? _sample ?? "Untitled" : Path.GetFileName(_path);
        this.FindControl<MenuItem>("RevertItem")!.IsEnabled = _path is not null || _sample is not null;
        Title = $"{(_edited.IsModified ? "* " : "")}{name} - Vellum.JSON5 Demo";
        _status.Text = _path ?? (_sample is null ? "No file" : "Sample");
        _saveState.Fill = _edited.IsModified ? Brushes.Gold : Brushes.LimeGreen;
        ToolTip.SetTip(_saveState, _edited.IsModified ? "Not saved" : "No changes");
    }

    /// <returns>Whether the text is now saved.</returns>
    private async Task<bool> SaveAsync(bool chooseName)
    {
        string? path = _path;

        if (chooseName || path is null)
        {
            IStorageFile? target = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                SuggestedFileName = path is null ? _sample ?? "untitled.json5" : Path.GetFileName(path),
                FileTypeChoices = FileTypes,
            });
            path = target?.TryGetLocalPath();
        }

        if (path is null)
        {
            return false;
        }

        try
        {
            _file.Save(path, _editor.Document.Text);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or EncoderFallbackException)
        {
            await Dialog.TellAsync(this, $"Could not save {path}: {ex.Message}");
            return false;
        }

        _sample = null;
        _path = path;
        _edited.MarkSaved();

        // Saving under a new name changes the title even when there was nothing to save.
        UpdateTitle();
        return true;
    }

    /// <returns>Whether the current text may be replaced or thrown away.</returns>
    private async Task<bool> ConfirmDiscardAsync()
    {
        if (!_edited.IsModified)
        {
            return true;
        }

        return await Dialog.AskToSaveAsync(this) switch
        {
            SaveChoice.Save => await SaveAsync(chooseName: false),
            SaveChoice.Discard => true,
            _ => false,
        };
    }

    private async Task OpenWithPickerAsync()
    {
        if (!await ConfirmDiscardAsync())
        {
            return;
        }

        IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions { FileTypeFilter = FileTypes });

        if (files is [var file] && file.TryGetLocalPath() is { } path)
        {
            await OpenFileAsync(path);
        }
    }

    private async void OnOpen(object? sender, RoutedEventArgs e) => await OpenWithPickerAsync();

    private async void OnSave(object? sender, RoutedEventArgs e) => await SaveAsync(chooseName: false);

    private async void OnSaveAs(object? sender, RoutedEventArgs e) => await SaveAsync(chooseName: true);

    private async void OnRewriteIndented(object? sender, RoutedEventArgs e) =>
        await RewriteAsync(new Json5WriterOptions { Indented = true });

    private async void OnRewritePretty(object? sender, RoutedEventArgs e) =>
        await RewriteAsync(Json5Rewrite.Pretty);

    private async void OnRewriteCompact(object? sender, RoutedEventArgs e) =>
        await RewriteAsync(default);

    private async void OnRewriteJson(object? sender, RoutedEventArgs e) =>
        await RewriteAsync(new Json5WriterOptions { Mode = Json5OutputMode.Json, Indented = true });

    private async void OnRewriteJsonc(object? sender, RoutedEventArgs e) =>
        await RewriteAsync(new Json5WriterOptions { Mode = Json5OutputMode.Jsonc, Indented = true });

    private async void OnCompare(object? sender, RoutedEventArgs e) => await CompareWithOriginalAsync();

    // Replaces the text with the writer's version of it, as one edit, so Undo brings the old text back.
    private async Task RewriteAsync(Json5WriterOptions options)
    {
        string? rewritten = await TryRewriteAsync(options);

        if (rewritten is not null)
        {
            _editor.Document.Replace(0, _editor.Document.TextLength, rewritten);
        }
    }

    /// <summary>
    /// Opens a window with the text beside its round trip (loaded with comments, written as indented JSON5), leaving
    /// the text as it is. Tells the user and returns <see langword="null"/> when the text is not valid JSON5.
    /// </summary>
    public async Task<CompareWindow?> CompareWithOriginalAsync()
    {
        string original = _editor.Document.Text;
        string? roundTrip = await TryRewriteAsync(new Json5WriterOptions { Indented = true });

        if (roundTrip is null)
        {
            return null;
        }

        var compare = new CompareWindow(original, roundTrip) { Icon = Icon };
        compare.Show(this);
        return compare;
    }

    private async Task<string?> TryRewriteAsync(Json5WriterOptions options)
    {
        try
        {
            return Json5Rewrite.Of(_editor.Document.Text, options);
        }
        catch (Json5Exception)
        {
            await Dialog.TellAsync(this, "The text is not valid JSON5, so it cannot be rewritten.");
        }
        catch (ArgumentException ex)
        {
            await Dialog.TellAsync(this, ex.Message);
        }

        return null;
    }

    private async void OnExportComments(object? sender, RoutedEventArgs e)
    {
        IStorageFile? target = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export as JSON; the comment file goes beside it",
            SuggestedFileName = (_path is null ? "untitled" : Path.GetFileNameWithoutExtension(_path)) + ".json",
            FileTypeChoices = JsonTypes,
        });

        if (target?.TryGetLocalPath() is { } path)
        {
            await ExportCommentsAsync(path);
        }
    }

    // Picks the JSON file, then uses its comment file if it lies beside it, or asks for one.
    private async void OnMergeComments(object? sender, RoutedEventArgs e)
    {
        if (!await ConfirmDiscardAsync())
        {
            return;
        }

        IReadOnlyList<IStorageFile> files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions { Title = "Choose the JSON file", FileTypeFilter = JsonTypes });

        if (files is not [var file] || file.TryGetLocalPath() is not { } jsonPath)
        {
            return;
        }

        string commentPath = Json5CommentFiles.CommentPathFor(jsonPath);

        if (!File.Exists(commentPath))
        {
            files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = $"Choose the comment file for {Path.GetFileName(jsonPath)}",
                FileTypeFilter = JsonTypes,
            });

            if (files is not [var comments] || comments.TryGetLocalPath() is not { } chosen)
            {
                return;
            }

            commentPath = chosen;
        }

        await MergeCommentsAsync(jsonPath, commentPath);
    }

    /// <summary>
    /// Writes the text as indented plain JSON to <paramref name="jsonPath"/>, and its comments to the comment file
    /// beside it. The text stays as it is. Tells the user and returns false when it cannot be exported.
    /// </summary>
    public async Task<bool> ExportCommentsAsync(string jsonPath)
    {
        try
        {
            Json5CommentFiles.Export(_editor.Document.Text, jsonPath);
        }
        catch (Json5Exception)
        {
            await Dialog.TellAsync(this, "The text is not valid JSON5, so it cannot be exported.");
            return false;
        }
        catch (ArgumentException ex)
        {
            await Dialog.TellAsync(this, ex.Message);
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            await Dialog.TellAsync(this, $"Could not export to {jsonPath}: {ex.Message}");
            return false;
        }

        _status.Text = $"Exported {Path.GetFileName(jsonPath)} and {Path.GetFileName(Json5CommentFiles.CommentPathFor(jsonPath))}.";
        return true;
    }

    /// <summary>
    /// Merges a JSON file and its comment file into a new untitled document, unsaved, and lists any comment that
    /// could not be placed. Tells the user and returns false, leaving the open document, when a file cannot be read.
    /// The caller asks to save the open document first.
    /// </summary>
    public async Task<bool> MergeCommentsAsync(string jsonPath, string commentPath)
    {
        Json5CommentFiles.Merged merged;

        try
        {
            merged = Json5CommentFiles.Merge(jsonPath, commentPath);
        }
        catch (Exception ex) when (ex is Json5Exception or IOException or UnauthorizedAccessException or DecoderFallbackException)
        {
            await Dialog.TellAsync(this, $"Could not merge {Path.GetFileName(jsonPath)} and {Path.GetFileName(commentPath)}: {ex.Message}");
            return false;
        }

        Show(new Json5File(merged.Text, HasByteOrderMark: false), path: null, saved: false);

        int count = merged.Unplaced.Count;
        _status.Text = count == 0 ? "Merged: every comment placed." : $"Merged: {count} {(count == 1 ? "comment" : "comments")} not placed.";

        if (count > 0)
        {
            string lead = count == 1 ? "1 comment was not placed" : $"{count} comments were not placed";
            await Dialog.TellAsync(this, $"{lead}: its place is gone or its array item changed.\n\n{string.Join('\n', merged.Unplaced)}");
        }

        return true;
    }


    private void AddSamples()
    {
        MenuItem menu = this.FindControl<MenuItem>("SamplesMenu")!;

        foreach (string name in Samples.Names)
        {
            var item = new MenuItem { Header = name, Tag = name };
            item.Click += async (_, _) =>
            {
                if (await ConfirmDiscardAsync())
                {
                    ShowSample(name);
                }
            };
            menu.Items.Add(item);
        }
    }

    private async Task NewAsync()
    {
        if (await ConfirmDiscardAsync())
        {
            Show(new Json5File("", HasByteOrderMark: false), path: null);
        }
    }

    // Reads the file or sample again, so it also picks up what changed on disk.
    private async Task RevertAsync()
    {
        if (_edited.IsModified && !await Dialog.AskToRevertAsync(this))
        {
            return;
        }

        if (_path is not null)
        {
            await OpenFileAsync(_path);
        }
        else if (_sample is not null)
        {
            ShowSample(_sample);
        }
    }

    private void OnDragOver(object? sender, DragEventArgs e)
    {
        if (e.DataTransfer.Contains(DataFormat.File))
        {
            e.DragEffects = DragDropEffects.Copy;
            e.Handled = true;
        }
    }

    // Only files are taken here; dragged text is left to the editor.
    private async void OnDrop(object? sender, DragEventArgs e)
    {
        if (e.DataTransfer.TryGetFiles() is not [var file, ..] || file.TryGetLocalPath() is not { } path)
        {
            return;
        }

        e.Handled = true;

        if (await ConfirmDiscardAsync())
        {
            await OpenFileAsync(path);
        }
    }

    private void UpdatePosition()
    {
        var caret = _editor.TextArea.Caret;
        _position.Text = $"Ln {caret.Line}, Col {caret.Column}";
    }

    private void GoToError()
    {
        if (_problems.List.Count > 0)
        {
            MoveCaretTo(_problems.List[0], focusEditor: true);
        }
    }

    private void GoToSelectedProblem(bool focusEditor)
    {
        if (_problemList.SelectedIndex is >= 0 and var index && index < _problems.List.Count)
        {
            MoveCaretTo(_problems.List[index], focusEditor);
        }
    }

    // The list keeps the focus while it is moved through with the keys; a click hands it to the text.
    private void MoveCaretTo(Json5Problem problem, bool focusEditor)
    {
        _editor.CaretOffset = Math.Min(problem.CharOffset, _editor.Document.TextLength);
        _editor.TextArea.Caret.BringCaretToView();

        if (focusEditor)
        {
            _editor.TextArea.Focus();
        }
    }

    private async void OnNew(object? sender, RoutedEventArgs e) => await NewAsync();

    private async void OnRevert(object? sender, RoutedEventArgs e) => await RevertAsync();

    private void OnUndo(object? sender, RoutedEventArgs e) => _editor.Undo();

    private void OnRedo(object? sender, RoutedEventArgs e) => _editor.Redo();

    private void OnCut(object? sender, RoutedEventArgs e) => _editor.Cut();

    private void OnCopy(object? sender, RoutedEventArgs e) => _editor.Copy();

    private void OnPaste(object? sender, RoutedEventArgs e) => _editor.Paste();

    // The search box's buttons stay disabled unless the text has had the focus, so it gets it first. Open() then
    // leaves it there, where typing would edit the file: move it to the box once that is laid out.
    private void OnFind(object? sender, RoutedEventArgs e)
    {
        _editor.TextArea.Focus();
        _editor.SearchPanel.Open();
        Avalonia.Threading.Dispatcher.UIThread.Post(
            _editor.SearchPanel.Reactivate,
            Avalonia.Threading.DispatcherPriority.Input);
    }

    private async void OnManual(object? sender, RoutedEventArgs e) => await About.OpenManualAsync(this);

    private async void OnAbout(object? sender, RoutedEventArgs e) => await Dialog.TellAsync(this, About.Text);

    private void OnExit(object? sender, RoutedEventArgs e) => Close();

    protected override async void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Handled || !e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.Key is not (Key.N or Key.O or Key.S))
        {
            return;
        }

        e.Handled = true;

        if (e.Key == Key.N)
        {
            await NewAsync();
        }
        else if (e.Key == Key.O)
        {
            await OpenWithPickerAsync();
        }
        else
        {
            await SaveAsync(chooseName: e.KeyModifiers.HasFlag(KeyModifiers.Shift));
        }
    }

    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);

        if (_closeConfirmed || !_edited.IsModified)
        {
            return;
        }

        // Closing cannot wait for the answer: cancel now and close again once it is given.
        e.Cancel = true;

        if (await ConfirmDiscardAsync())
        {
            _closeConfirmed = true;
            Close();
        }
    }
}
