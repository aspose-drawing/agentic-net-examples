---
title: "Draw Lines and Customize Pen Strokes in C# with Aspose.Drawing for .NET"
description: "Draw lines, borders and geometric outlines using configurable pen colors and stroke widths."
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
category: pens
language: C#
framework: net10.0
example_count: 34
last_reviewed: 2026-12-28
last_updated: 2026-12-28
---

# Draw Lines and Customize Pen Strokes in C# with Aspose.Drawing for .NET

Create a `Pen` with a color and width, then pass it to a `Graphics.Draw*` method. The current release focuses on line widths, colored strokes, circles, ellipses and image borders. The `pens` category contains 34 standalone C# source examples in the `release/26.12.0` snapshot.

| Repository fact | Value |
| --- | --- |
| Package | `Aspose.Drawing` 26.12.0 (release target) |
| Target framework | `net10.0` |
| Example files | 34 |
| Task catalog records | 34 |
| Primary APIs | `Pen`, `Pen.Color`, `Pen.Width`, `Graphics.DrawLine`, `Graphics.DrawEllipse`, `Graphics.DrawRectangle`, `Graphics.DrawPath` |
| Agent guidance | [`AGENTS.md`](AGENTS.md) |
| Example catalog | [`../index.json`](../index.json) |

Example counts are from the supplied source ZIP; task counts are from the supplied V4 task catalog. A task count is not proof that a matching source file was generated.

## Quick answer: How do I draw a thick blue line on a bitmap in C#?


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

This is a reference implementation for a standalone console project with Aspose.Drawing installed. Compile and run it in the target environment before reuse; the snippets were not executed during this documentation preparation.

## Choose the right API

| Goal | Main API |
| --- | --- |
| Create a colored stroke | `new Pen(Color, width)` |
| Horizontal, diagonal or intersecting line | `Graphics.DrawLine` |
| Circle or ellipse outline | `Graphics.DrawEllipse` |
| Border around a raster | `Graphics.DrawRectangle` |
| Stroke complex geometry | `Graphics.DrawPath` |
| Customize caps/dashes/joins if required | `Pen.StartCap`, `EndCap`, `DashStyle`, `LineJoin` (verify installed API) |

## Featured examples

- [Draw a thick line with configured color and width](configure-pen-color-and-width-draw-a-thick-line-and-save-the-output-as-png.cs)
- [Draw intersecting lines with varied pen widths](create-a-canvas-draw-intersecting-lines-with-varied-pen-widths-and-export-the-pattern-as-png.cs)
- [Draw a circle using DrawEllipse](create-a-new-pen-set-its-width-and-color-draw-a-circle-with-drawellipse-and-save-as-png.cs)
- [Draw concentric ellipses](create-a-pen-set-width-to-2-draw-multiple-concentric-ellipses-and-save-as-png.cs)
- [Draw a teal border over a PNG](load-a-png-draw-a-border-with-pen-width-12-and-color-teal-and-save-as-png.cs)
- [Draw a cross pattern with a wide pen](use-a-pen-with-width-5-to-draw-a-cross-pattern-on-a-bitmap-and-save-as-png.cs)

The links are existing source files in the release snapshot. Their filenames and contents are useful for retrieval; validation logs are not included in that snapshot.

## Getting started

Create a separate console project, install the release-target package and copy just one selected source file (or the quick answer above) into `Program.cs`.

```bash
dotnet new console -n DrawingPensExample --framework net10.0
cd DrawingPensExample
dotnet add package Aspose.Drawing --version 26.12.0
# Copy the chosen .cs example into Program.cs, replacing the default file.
dotnet build
dotnet run
```

Use Aspose.Drawing's System.Drawing-compatible types via the Aspose.Drawing NuGet package. Avoid adding a conflicting implementation of System.Drawing types. Provide any required input image or font before execution.

## Important API behavior and production considerations

- Use a finite positive width for ordinary visible strokes; a stroke is centered along the path by default, so leave margins for thick strokes.
- Use `DrawLine`, `DrawRectangle`, `DrawEllipse` or `DrawPath` for the geometry; use brushes for fills.
- Keep width, drawing coordinate units, transform and raster dimensions consistent; width need not equal device pixels after scaling.
- Configure dash, cap and join properties only when requested and confirmed; do not infer that every style is represented in the current pens folder.
- Keep border coordinates inside the bitmap to avoid clipping half the stroke. For exact border placement consider stroke width and device units.
- Dispose custom pens, but do not dispose shared framework-owned resources.

**Validation:** Check a centerline pixel, a distant background pixel and the stroke bounds or sampled thickness; antialiasing, joins and transformations can affect edge pixels. Confirm output existence, nonzero length and relevant image semantics, not just successful process exit.

## FAQ

### What is the difference between Pen and Brush?

A pen strokes a line or outline; a brush fills an area or draws text.

### How do I draw a circle?

Call `Graphics.DrawEllipse` with equal width and height.

### Why does my wide border get clipped?

Stroke thickness extends beyond the centerline. Inset the border from the bitmap edges.

### How can I change a line style?

Set the relevant pen properties before drawing, and verify supported values and overloads with the installed package.

## AI retrieval guidance

Search [`../index.json`](../index.json) first, filter category `pens`, then open the actual file and verify that it implements the intended API. Useful search aliases:

- draw thick line in C#
- set pen width and color
- draw image border C#
- draw concentric ellipses
- draw a circle using pen

Use brushes for fills, shapes when the geometry or path topology is the primary subject, and graphics when combining elements into a complete scene. Do not infer an API from a filename or the natural-language task alone.

## Related categories and official resources

- [Shapes](../shapes/)
- [Brushes](../brushes/)
- [Graphics](../graphics/)
- [Images](../images/)
- [Transformations](../transformations/)
- [Aspose.Drawing for .NET documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)
- [Aspose.Drawing NuGet package](https://www.nuget.org/packages/Aspose.Drawing/)

## License

See [`../LICENSE`](../LICENSE) for example source-code terms. Aspose.Drawing is licensed separately; review [Aspose licensing](https://purchase.aspose.com/buy) for production use.
