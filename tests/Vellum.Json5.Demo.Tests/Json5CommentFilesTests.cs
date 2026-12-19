// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

namespace Vellum.Json5.Demo.Tests;

public sealed class Json5CommentFilesTests : IDisposable
{
    private readonly string _folder = Path.Combine(Paths.Root, ".scratch", Guid.NewGuid().ToString("N"));

    public Json5CommentFilesTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void The_comment_file_is_named_after_the_json_file()
    {
        Assert.Equal(Path.Combine("x", "settings.comments.json"), Json5CommentFiles.CommentPathFor(Path.Combine("x", "settings.json")));
        Assert.Equal(Path.Combine("x", "data.comments.json"), Json5CommentFiles.CommentPathFor(Path.Combine("x", "data")));
    }

    [Fact]
    public void Export_then_merge_gives_back_the_comments_in_json_spellings()
    {
        string json = Path.Combine(_folder, "settings.json");

        Json5CommentFiles.Export("// head\n{ port /* TCP */ : 0x1F90, tags: ['a' /* first */] }", json);
        Json5CommentFiles.Merged merged = Json5CommentFiles.Merge(json, Json5CommentFiles.CommentPathFor(json));

        Assert.Equal("{\n  \"port\": 8080,\n  \"tags\": [\n    \"a\"\n  ]\n}", File.ReadAllText(json));
        Assert.Contains("\"text\": \" TCP \"", File.ReadAllText(Json5CommentFiles.CommentPathFor(json)));
        Assert.Equal("// head\n{\n  /* TCP */\n  port: 8080,\n  tags: [\n    \"a\" /* first */\n  ]\n}", merged.Text);
        Assert.Empty(merged.Unplaced);
    }

    [Fact]
    public void Comments_whose_place_is_gone_are_listed()
    {
        string json = Path.Combine(_folder, "settings.json");
        Json5CommentFiles.Export("{ a: 1, // one\n b: 2, // two\n }", json);
        File.WriteAllText(json, """{"a":1}""");

        Json5CommentFiles.Merged merged = Json5CommentFiles.Merge(json, Json5CommentFiles.CommentPathFor(json));

        Assert.Equal("{\n  a: 1 // one\n}", merged.Text);
        Assert.Equal(["$.b, after: // two"], merged.Unplaced);
    }

    [Theory]
    [InlineData("{a:", typeof(Json5Exception))]
    [InlineData("{a: NaN}", typeof(ArgumentException))]
    public void Text_that_cannot_be_exported_writes_no_files(string text, Type error)
    {
        string json = Path.Combine(_folder, "settings.json");

        Assert.Throws(error, () => Json5CommentFiles.Export(text, json));
        Assert.Empty(Directory.GetFiles(_folder));
    }
}
