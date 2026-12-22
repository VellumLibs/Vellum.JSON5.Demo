# Vellum.JSON5 Demo App

A desktop app that opens, highlights, edits and saves JSON5 and JSON files. It demonstrates
[Vellum.JSON5](https://www.nuget.org/packages/Vellum.Json5), a JSON5 library for .NET, and uses it as its NuGet
package, as any other program would.

## Download

A Windows x64 build, which does not need .NET installed, is on the
[releases page](https://github.com/VellumLibs/Vellum.JSON5.Demo/releases).

## Build, test and run

Needs the .NET 10 SDK.

Some tests run the [json5-tests](https://github.com/json5/json5-tests) corpus, a git submodule. Without it they are
skipped; to have it, clone with `--recurse-submodules`, or run `git submodule update --init` afterwards.

```sh
dotnet build Vellum.JSON5.Demo.slnx
dotnet test --solution Vellum.JSON5.Demo.slnx
dotnet run --project src/Vellum.Json5.Demo
```

To open a file at the start, add it after `--`. Without one, the app shows a tour of the syntax.

## What it shows

| In the app | What the library does |
| --- | --- |
| The error list and the message at the right of the status bar | Scans the whole text and reports every syntax error with how to fix it. Click one to go there. |
| **Rewrite** | Writes the text as indented, pretty or compact JSON5, as JSON with comments, or as plain JSON |
| **Rewrite > Compare with the original** | Loads the text with its comments and writes it again, side by side |
| **Comments** | Exports plain JSON and a comment file, and merges them back |

## Use

| Keys | Command |
| --- | --- |
| Ctrl+N | New document |
| Ctrl+O | Open a file; you can also drop one on the window |
| Ctrl+S, Ctrl+Shift+S | Save, Save As |
| Ctrl+Z, Ctrl+Y | Undo, Redo |
| Ctrl+X, Ctrl+C, Ctrl+V | Cut, Copy, Paste |
| Ctrl+F | Find |

- **File > Open sample** opens a sample built into the app. Saving it asks where to put it.
- **File > Revert** reads the open file or sample again.
- Files must be UTF-8. Saving keeps the byte order mark and line endings.
- The dot in the status bar is green when there is nothing to save and yellow when there is.
- Highlighting marks errors it can see in a single token. It does not parse; the wavy underlines and the error list,
  which scan the whole text, catch the rest.

## Samples

| File | Shows |
| --- | --- |
| `samples/tour.json5` | The features JSON5 adds to JSON |
| `samples/strings-and-names.json5` | Escapes, unquoted names, nesting |
| `samples/comments.json5` | Comments in every position |
| `samples/pretty.json5` | A settings file to try the pretty output on |
| `samples/mistakes.json5` | Errors, one on each line marked `wrong:` |

## Where to look

| Path | What |
| --- | --- |
| `src/Vellum.Json5.Demo/Json5Problems.cs` | Scanning for every error, and error positions |
| `src/Vellum.Json5.Demo/Json5Rewrite.cs` | Loading and writing a document |
| `src/Vellum.Json5.Demo/Json5CommentFiles.cs` | Comments kept apart from the data |
| `src/Vellum.Json5.Demo/Grammar/` | The TextMate grammar used for highlighting |
| `docs/` | The library's manual, also under **Help > Manual** |

## Problems and questions

Report problems with the demo or the library in [issues](https://github.com/VellumLibs/Vellum.JSON5.Demo/issues).

## License

The demo is MIT licensed: see [LICENSE.md](LICENSE.md). The library's package in `packages/` is not open source: see
[packages/LICENSE.md](packages/LICENSE.md). What changed in it: [packages/CHANGELOG.md](packages/CHANGELOG.md).
Other components: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
