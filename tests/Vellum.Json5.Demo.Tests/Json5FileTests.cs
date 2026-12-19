// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using System.Text;

namespace Vellum.Json5.Demo.Tests;

public sealed class Json5FileTests : IDisposable
{
    private readonly string _folder = Path.Combine(Paths.Root, ".scratch", Guid.NewGuid().ToString("N"));

    public Json5FileTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Write(byte[] bytes)
    {
        string path = Path.Combine(_folder, "file.json5");
        File.WriteAllBytes(path, bytes);
        return path;
    }

    [Theory]
    [InlineData("{a: 1}\n")]
    [InlineData("{\r\n  a: 'é',\r\n}")]
    [InlineData("[1,\r2]")]
    [InlineData("﻿{}\n")]
    [InlineData("")]
    public void Saving_what_was_loaded_keeps_every_byte(string content)
    {
        byte[] original = Encoding.UTF8.GetBytes(content);
        string path = Write(original);

        Json5File file = Json5File.Load(path);
        file.Save(path, file.Text);

        Assert.Equal(original, File.ReadAllBytes(path));
    }

    [Fact]
    public void The_byte_order_mark_is_not_part_of_the_text()
    {
        Json5File file = Json5File.Load(Write([0xEF, 0xBB, 0xBF, (byte)'1']));

        Assert.Equal("1", file.Text);
        Assert.True(file.HasByteOrderMark);
    }

    [Theory]
    [InlineData(new byte[] { (byte)'\'', 0xE9, (byte)'\'' })]
    [InlineData(new byte[] { 0xFF, 0xFE, (byte)'1', 0 })]
    public void A_file_that_is_not_utf8_is_refused(byte[] bytes)
    {
        string path = Write(bytes);

        Assert.Throws<DecoderFallbackException>(() => Json5File.Load(path));
    }

    [Fact]
    public void Saving_leaves_no_other_file_behind()
    {
        string path = Write("1"u8.ToArray());

        Json5File.Load(path).Save(path, "2");

        Assert.Equal([path], Directory.GetFiles(_folder));
        Assert.Equal("2", File.ReadAllText(path));
    }
}
