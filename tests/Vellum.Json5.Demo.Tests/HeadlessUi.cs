// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Avalonia;
using Avalonia.Headless;

namespace Vellum.Json5.Demo.Tests;

/// <summary>Runs a test on the UI thread of one headless Avalonia session: real windows, nothing on screen.</summary>
internal static class HeadlessUi
{
    private static readonly Lazy<HeadlessUnitTestSession> Session =
        new(() => HeadlessUnitTestSession.StartNew(typeof(HeadlessUi)));

    // Found by name by the headless session.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UseHeadless(new AvaloniaHeadlessPlatformOptions());

    public static Task Run(Func<Task> test) => Session.Value.Dispatch(
        async () =>
        {
            await test();
            return true;
        },
        TestContext.Current.CancellationToken);
}
