// Copyright (c) 2026 Rathinosk(TM) Entertainment.
// SPDX-License-Identifier: MIT
// MIT License: See LICENSE.md in the root of the repository.

using Avalonia;
using Avalonia.Media;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;

namespace Vellum.Json5.Demo;

/// <summary>Draws a red wavy line under each problem in the text. The ranges follow the text as it is edited.</summary>
public sealed class ProblemUnderline : IBackgroundRenderer
{
    private static readonly Pen Wave = new(Brushes.Red, 1);

    private readonly TextSegmentCollection<TextSegment> _segments;
    private readonly TextDocument _document;

    public ProblemUnderline(TextDocument document)
    {
        _document = document;
        _segments = new TextSegmentCollection<TextSegment>(document);
    }

    public KnownLayer Layer => KnownLayer.Selection;

    /// <summary>The ranges now underlined, as (offset, length) in text order.</summary>
    public IEnumerable<(int Offset, int Length)> Ranges => _segments.Select(s => (s.StartOffset, s.Length));

    /// <summary>Replaces the underlines. A problem with no length (at the end of the text) marks the character before it.</summary>
    public void Set(IEnumerable<Json5Problem> problems)
    {
        _segments.Clear();

        foreach (Json5Problem problem in problems)
        {
            int start = Math.Min(problem.CharOffset, _document.TextLength);
            int length = Math.Min(problem.CharLength, _document.TextLength - start);

            // At the end of the text, or on a line break, there is nothing to draw on: mark the character before.
            bool atBreak = length == 0 || (start < _document.TextLength && _document.GetCharAt(start) is '\n' or '\r');

            if (atBreak && start > 0)
            {
                start--;
                length = 1;
            }

            if (length > 0)
            {
                _segments.Add(new TextSegment { StartOffset = start, Length = length });
            }
        }
    }

    public void Draw(TextView textView, DrawingContext drawingContext)
    {
        if (!textView.VisualLinesValid)
        {
            return;
        }

        foreach (TextSegment segment in _segments.FindOverlappingSegments(
            textView.VisualLines[0].FirstDocumentLine.Offset,
            textView.VisualLines[^1].LastDocumentLine.EndOffset - textView.VisualLines[0].FirstDocumentLine.Offset))
        {
            foreach (Rect rect in BackgroundGeometryBuilder.GetRectsForSegment(textView, segment))
            {
                DrawWave(drawingContext, rect.Left, rect.Right, rect.Bottom - 1);
            }
        }
    }

    private static void DrawWave(DrawingContext context, double left, double right, double y)
    {
        var points = new StreamGeometry();

        using (StreamGeometryContext path = points.Open())
        {
            path.BeginFigure(new Point(left, y), isFilled: false);
            bool up = true;

            for (double x = left + 2; x < right + 2; x += 2)
            {
                path.LineTo(new Point(Math.Min(x, right), up ? y - 2 : y));
                up = !up;
            }

            path.EndFigure(isClosed: false);
        }

        context.DrawGeometry(null, Wave, points);
    }
}
