---
name: "Aspose.Drawing Graphics Agent"
category: graphics
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
parent: ../AGENTS.md
version: "1.0"
example_count: 17
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: "Create a canvas and combine drawing primitives, fills, source images and text into a raster scene"
primary_apis: ["Bitmap", "Graphics.FromImage", "Graphics.Clear", "Graphics.DrawLine", "Graphics.DrawRectangle", "Graphics.FillEllipse", "Graphics.DrawImage", "Graphics.DrawString", "Graphics.SmoothingMode", "Bitmap.Save"]
search_intents: ["create graphics from bitmap C#", "draw multiple shapes on an image", "create composite PNG", "2D graphics rendering in .NET", "overlay shapes on image"]
related_categories: ["../images/", "../brushes/", "../pens/", "../shapes/", "../text/", "../transformations/", "../conversion/"]
---

# Aspose.Drawing Graphics Agent Instructions

## Mission and precedence

Act as a C# 2D-graphics engineer for Aspose.Drawing for .NET. Follow [repository-level AGENTS.md](../AGENTS.md) and this category's focused guidance. Use the installed `Aspose.Drawing` package and official reference as the authority for methods, overloads, properties, enums and supported formats.

**Primary intent:** Create a canvas and combine drawing primitives, fills, source images and text into a raster scene. The release snapshot has 17 C# files; the task catalog has 19 records. Do not equate these totals with successful task coverage or validated builds.

## Category boundary

**In scope:** Complete graphics scenes, drawing-surface initialization, layered shapes, text and image overlays, antialiasing, coordinate transforms and raster export.

**Related or out of scope:** If the primary question concerns a fill, stroke, path, text, transform, format conversion or image processing operation, select that specific category instead. Avoid unrelated UI, web service, remote download, external SDK or other Aspose-product code.

## Canonical API map

| Goal | Main API |
| --- | --- |
| Start a new canvas | `Bitmap`, `Graphics.FromImage`, `Graphics.Clear` |
| Draw and fill elements | `Pen`, `Brush`, `Graphics.Draw*`, `Graphics.Fill*` |
| Layer a source raster | `Graphics.DrawImage` |
| Render a label | `Graphics.DrawString`, `Font` |
| Improve geometric edge quality | `SmoothingMode.AntiAlias` |
| Export the completed scene | `Bitmap.Save`, `ImageFormat` |

## Hard rules and API truths

- Create the destination bitmap before acquiring its drawing surface. Use a writable pixel format for the surface.
- Draw the background first, then scene elements in their intended z-order. Set rendering and compositing options before the affected calls.
- Use separate source and destination bitmaps when scaling or compositing loaded images. Do not silently overwrite the source.
- Use `Graphics.Save` and `Restore` for temporary state or explicitly reset transforms/clips when appropriate.
- Keep text, geometric smoothing and image interpolation settings distinct; dispose each owned resource.
- Close the graphics surface before writing the final bitmap. Save only after the scene is complete.

## Canonical answer

How do I draw several shapes onto one bitmap in C#?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
const string output = "composite-scene.png";
using Bitmap bitmap = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
using (Graphics graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    graphics.SmoothingMode = SmoothingMode.AntiAlias;
    using SolidBrush brush = new SolidBrush(Color.LightSkyBlue);
    using Pen pen = new Pen(Color.Navy, 4);
    graphics.FillEllipse(brush, 30, 30, 120, 120);
    graphics.DrawEllipse(pen, 30, 30, 120, 120);
    graphics.DrawRectangle(pen, 180, 40, 110, 100);
    graphics.DrawLine(pen, 30, 190, 290, 190);
}

bitmap.Save(output, ImageFormat.Png);
if (!File.Exists(output) || new FileInfo(output).Length == 0)
    throw new InvalidOperationException("PNG output was not created.");

Console.WriteLine($"Created {output} ({bitmap.Width} x {bitmap.Height}).");
```


**Expected result:** A 320 × 240 PNG containing a blue circle, outlined rectangle, and horizontal line on a white canvas.

This reference pattern is illustrative; run its build and output checks against the targeted package before treating it as a verified example.

## Example contract

- Deliver one self-contained, independently executable C# file demonstrating the category's primary intent.
- Use explicit types and the smallest sufficient namespace set: `System`, `System.Drawing`, and `System.Drawing.Imaging` when saving; `System.Drawing.Drawing2D` for path, transformation or rendering types. Use `System.IO` for path/file checks. Add `System.Drawing.Text` only when using text rendering hints or font collection APIs.
- Add only namespaces used by actual code and let the Aspose.Drawing package provide System.Drawing-compatible types. Do not introduce native GDI+ or a competing System.Drawing package.
- Prefer local, deterministic inputs; generate a source bitmap when that is feasible. If loading a user asset or font is essential, state the requirement and fail clearly when it cannot be satisfied.
- Keep source and destination paths separate, bound image size, and dispose owned images, drawing surfaces, pens, brushes, fonts, paths, regions and matrices.
- Match filename and metadata to the code. If metadata is used, follow the parent convention: `Title`, `Common Searches`, and `Tags`, with natural, task-specific phrases.
- Preserve useful developer comments and existing XML documentation; do not silently rename published examples or invent missing API coverage.

## Validation and production rules

1. Verify the overloads, enums and runtime assumptions against Aspose.Drawing 26.12.0 or the configured installed version.
2. Compile only the intended example in an isolated console project targeting `net10.0`, then run it.
3. Confirm successful exit and inspect meaningful output. Confirm file format/dimensions and inspect the expected layers or representative interior pixels. Use a visual comparison in a fixed font and rendering environment when multiple objects overlap.
4. Check matching file extension/format, nonempty output and dimensions. Reopen the saved image when persistence or conversion is the primary objective.
5. Treat external inputs as untrusted and do not overwrite source assets, leak data, embed license paths/secrets, or suppress failures. Apply resource limits and dispose owned resources.
6. Record evidence of build/runtime and semantic validation before publication. Do not label a candidate as validated from its filename or presence in the index.

## Anti-patterns

Reject unverified APIs, incompatible format or pixel-format assumptions, unrelated third-party dependencies, excessive canvas sizes, missing assets, untracked environment-specific font assumptions, and examples that catch errors but still report success.

## AI retrieval and discoverability

Search the root [index.json](../index.json) by category, exact API and task intent; inspect the referenced .cs file before recommending or adapting it. Use natural search phrases such as:

- create graphics from bitmap C#
- draw multiple shapes on an image
- create composite PNG
- 2D graphics rendering in .NET
- overlay shapes on image

## Related knowledge

- [Category overview](README.md)
- [Images](../images/)
- [Brushes](../brushes/)
- [Pens](../pens/)
- [Shapes](../shapes/)
- [Text](../text/)
- [Transformations](../transformations/)
- [Conversion](../conversion/)
- [Official Aspose.Drawing documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)

## Definition of done

The example matches the task, uses a supported Aspose.Drawing API and correct namespaces, compiles and executes in the target environment, produces and checks the stated image result, and is easy to retrieve without overstating validation or feature support.
