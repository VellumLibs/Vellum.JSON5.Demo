# Third-party notices

The demo uses these components, restored from nuget.org. Each keeps its own license.

## In the built application

| Component | Version | Copyright | License |
| --- | --- | --- | --- |
| Avalonia (with its desktop, theme and platform packages) | 12.2.2 | 2013-2026 The AvaloniaUI Project | MIT |
| Avalonia.AvaloniaEdit, AvaloniaEdit.TextMate | 12.0.0 | 2017-2026 The AvaloniaUI Project | MIT |
| ANGLE (Avalonia.Angle.Windows.Natives) | 2.1.27548 | 2018 The ANGLE Project Authors | BSD, below |
| TextMateSharp, TextMateSharp.Grammars | 3.0.1 | Daniel Peñalba | MIT |
| GregsEx | 0.5.7 | Sébastien Ros | MIT |
| SkiaSharp and its native assets | 3.119.4 | Microsoft Corporation | MIT |
| HarfBuzzSharp and its native assets | 8.3.1.3 | Microsoft Corporation | MIT |
| MicroCom.Runtime | 0.11.7 | Nikita Tsukanov | MIT |
| Tmds.DBus.Protocol | 0.94.1 | Tom Deseyn | MIT |

The native libraries of SkiaSharp and HarfBuzzSharp, and GregsEx, contain work by others, as does the .NET runtime in a
self-contained build. Their notices are in those packages, and the downloadable build has copies in `notices/`.
TextMateSharp.Grammars holds grammars written by others; its package carries no notice files.

The JSON5 grammar in `src/Vellum.Json5.Demo/Grammar/` is MIT licensed: see the license beside it.

## Used by the tests only

| Component | Version | License |
| --- | --- | --- |
| Avalonia.Headless | 12.2.2 | MIT |
| xunit.v3 | 4.0.4 | Apache-2.0 |
| json5-tests (git submodule at `samples/json5-tests`) | commit ceb24d4 | MIT |

## MIT License

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

## ANGLE

```text
// Copyright 2018 The ANGLE Project Authors.
// All rights reserved.
//
// Redistribution and use in source and binary forms, with or without
// modification, are permitted provided that the following conditions
// are met:
//
//     Redistributions of source code must retain the above copyright
//     notice, this list of conditions and the following disclaimer.
//
//     Redistributions in binary form must reproduce the above
//     copyright notice, this list of conditions and the following
//     disclaimer in the documentation and/or other materials provided
//     with the distribution.
//
//     Neither the name of TransGaming Inc., Google Inc., 3DLabs Inc.
//     Ltd., nor the names of their contributors may be used to endorse
//     or promote products derived from this software without specific
//     prior written permission.
//
// THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
// "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
// LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS
// FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE
// COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT,
// INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING,
// BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
// LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
// CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT
// LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN
// ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE
// POSSIBILITY OF SUCH DAMAGE.
```
