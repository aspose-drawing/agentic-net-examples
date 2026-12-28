---
name: "Aspose.Drawing Pens Agent"
category: pens
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
parent: ../AGENTS.md
version: "1.0"
example_count: 34
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: "Draw lines, borders and geometric outlines using configurable pen colors and stroke widths"
primary_apis: ["Pen", "Pen.Color", "Pen.Width", "Graphics.DrawLine", "Graphics.DrawEllipse", "Graphics.DrawRectangle", "Graphics.DrawPath"]
search_intents: ["draw thick line in C#", "set pen width and color", "draw image border C#", "draw concentric ellipses", "draw a circle using pen"]
related_categories: ["../shapes/", "../brushes/", "../graphics/", "../images/", "../transformations/"]
---

# Aspose.Drawing Pens Agent Instructions

## Mission and precedence

Act as a C# 2D-graphics engineer for Aspose.Drawing for .NET. Follow [repository-level AGENTS.md](../AGENTS.md) and this category's focused guidance. Use the installed `Aspose.Drawing` package and official reference as the authority for methods, overloads, properties, enums and supported formats.

**Primary intent:** Draw lines, borders and geometric outlines using configurable pen colors and stroke widths. The release snapshot has 34 C# files; the task catalog has 34 records. Do not equate these totals with successful task coverage or validated builds.

## Category boundary

**In scope:** Pen construction, width and color, strokes on lines, circles, ellipses, polygons and rectangle borders, intersecting strokes and outlines over loaded images. Style properties such as line joins or caps are relevant when verified for the task.

**Related or out of scope:** Use brushes for fills, shapes when the geometry or path topology is the primary subject, and graphics when combining elements into a complete scene. Avoid unrelated UI, web service, remote download, external SDK or other Aspose-product code.

## Canonical API map

| Goal | Main API |
| --- | --- |
| Create a colored stroke | `new Pen(Color, width)` |
| Horizontal, diagonal or intersecting line | `Graphics.DrawLine` |
| Circle or ellipse outline | `Graphics.DrawEllipse` |
| Border around a raster | `Graphics.DrawRectangle` |
| Stroke complex geometry | `Graphics.DrawPath` |
| Customize caps/dashes/joins if required | `Pen.StartCap`, `EndCap`, `DashStyle`, `LineJoin` (verify installed API) |

## Hard rules and API truths

- Use a finite positive width for ordinary visible strokes; a stroke is centered along the path by default, so leave margins for thick strokes.
- Use `DrawLine`, `DrawRectangle`, `DrawEllipse` or `DrawPath` for the geometry; use brushes for fills.
- Keep width, drawing coordinate units, transform and raster dimensions consistent; width need not equal device pixels after scaling.
- Configure dash, cap and join properties only when requested and confirmed; do not infer that every style is represented in the current pens folder.
- Keep border coordinates inside the bitmap to avoid clipping half the stroke. For exact border placement consider stroke width and device units.
- Dispose custom pens, but do not dispose shared framework-owned resources.

## Canonical answer

How do I draw a thick blue line on a bitmap in C#?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

const string output = "thick-line.png";
using Bitmap bitmap = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
using (Graphics graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    using Pen pen = new Pen(Color.RoyalBlue, 10);
    graphics.DrawLine(pen, 30, 120, 290, 120);
}
if (bitmap.GetPixel(160, 120).ToArgb() != Color.RoyalBlue.ToArgb())
    throw new InvalidOperationException("Expected line was not drawn.");
bitmap.Save(output, ImageFormat.Png);
if (!File.Exists(output) || new FileInfo(output).Length == 0)
    throw new InvalidOperationException("PNG output was not created.");

Console.WriteLine($"Created {output} ({bitmap.Width} x {bitmap.Height}).");
```


**Expected result:** A 320 × 240 PNG with a 10-unit blue horizontal stroke and white space on both sides.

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
3. Confirm successful exit and inspect meaningful output. Check a centerline pixel, a distant background pixel and the stroke bounds or sampled thickness; antialiasing, joins and transformations can affect edge pixels.
4. Check matching file extension/format, nonempty output and dimensions. Reopen the saved image when persistence or conversion is the primary objective.
5. Treat external inputs as untrusted and do not overwrite source assets, leak data, embed license paths/secrets, or suppress failures. Apply resource limits and dispose owned resources.
6. Record evidence of build/runtime and semantic validation before publication. Do not label a candidate as validated from its filename or presence in the index.

## Anti-patterns

Reject unverified APIs, incompatible format or pixel-format assumptions, unrelated third-party dependencies, excessive canvas sizes, missing assets, untracked environment-specific font assumptions, and examples that catch errors but still report success.

## AI retrieval and discoverability

Search the root [index.json](../index.json) by category, exact API and task intent; inspect the referenced .cs file before recommending or adapting it. Use natural search phrases such as:

- draw thick line in C#
- set pen width and color
- draw image border C#
- draw concentric ellipses
- draw a circle using pen

## Related knowledge

- [Category overview](README.md)
- [Shapes](../shapes/)
- [Brushes](../brushes/)
- [Graphics](../graphics/)
- [Images](../images/)
- [Transformations](../transformations/)
- [Official Aspose.Drawing documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)

## Definition of done

The example matches the task, uses a supported Aspose.Drawing API and correct namespaces, compiles and executes in the target environment, produces and checks the stated image result, and is easy to retrieve without overstating validation or feature support.
