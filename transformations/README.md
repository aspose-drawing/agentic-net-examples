---
title: "Translate, Rotate, Scale and Transform Graphics in C# with Aspose.Drawing for .NET"
description: "Apply global coordinate transformations or local path geometry transformations to 2D graphics."
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
category: transformations
language: C#
framework: net10.0
example_count: 75
last_reviewed: 2026-12-28
last_updated: 2026-12-28
---

# Translate, Rotate, Scale and Transform Graphics in C# with Aspose.Drawing for .NET

Use `Graphics.TranslateTransform`, `RotateTransform`, `ScaleTransform` or a `Matrix` to change drawing coordinates; use `GraphicsPath.Transform` to change the geometry of a particular path. The `transformations` category contains 75 standalone C# source examples in the `release/26.12.0` snapshot.

| Repository fact | Value |
| --- | --- |
| Package | `Aspose.Drawing` 26.12.0 (release target) |
| Target framework | `net10.0` |
| Example files | 75 |
| Task catalog records | 76 |
| Primary APIs | `Graphics.TranslateTransform`, `Graphics.RotateTransform`, `Graphics.ScaleTransform`, `Graphics.Transform`, `Graphics.ResetTransform`, `Matrix`, `MatrixOrder`, `GraphicsPath.Transform` |
| Agent guidance | [`AGENTS.md`](AGENTS.md) |
| Example catalog | [`../index.json`](../index.json) |

Example counts are from the supplied source ZIP; task counts are from the supplied V4 task catalog. A task count is not proof that a matching source file was generated.

## Quick answer: How do I translate a rectangle to a new position in C#?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

const string output = "translated-rectangle.png";
using Bitmap bitmap = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
using (Graphics graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    graphics.TranslateTransform(50, 40);
    using SolidBrush brush = new SolidBrush(Color.RoyalBlue);
    graphics.FillRectangle(brush, 20, 20, 100, 70);
    graphics.ResetTransform();
}
if (bitmap.GetPixel(90, 80).ToArgb() != Color.RoyalBlue.ToArgb() ||
    bitmap.GetPixel(25, 25).ToArgb() != Color.White.ToArgb())
    throw new InvalidOperationException("Translated rectangle was not rendered correctly.");
bitmap.Save(output, ImageFormat.Png);
if (!File.Exists(output) || new FileInfo(output).Length == 0)
    throw new InvalidOperationException("PNG output was not created.");

Console.WriteLine($"Created {output} ({bitmap.Width} x {bitmap.Height}).");
```

**Expected result:** A 320 × 240 PNG containing a blue rectangle at device position (70, 60), not at its original (20, 20) position.

This is a reference implementation for a standalone console project with Aspose.Drawing installed. Compile and run it in the target environment before reuse; the snippets were not executed during this documentation preparation.

## Choose the right API

| Goal | Main API |
| --- | --- |
| Move the origin | `Graphics.TranslateTransform` |
| Rotate coordinates | `Graphics.RotateTransform` |
| Scale coordinates | `Graphics.ScaleTransform` |
| Combine or set affine transforms | `Matrix`, `Graphics.Transform`, `MatrixOrder` |
| Apply shear or reflection | `Matrix` with explicit coefficients, or verified matrix operations |
| Transform one geometry only | `GraphicsPath.Transform` |
| Restore global coordinates | `Graphics.ResetTransform`, `Graphics.Save`, `Graphics.Restore` |

## Featured examples

- [Apply a series of coordinate transforms](apply-a-series-of-coordinate-transformations-to-a-drawing-render-and-save-the-result-as-png.cs)
- [Translate a rectangle by 40 pixels](create-a-450x300-bitmap-translate-drawing-coordinates-by-40-pixels-draw-a-rectangle-and-save-as-png.cs)
- [Rotate coordinates by 45 degrees and draw an ellipse](create-a-700x500-bitmap-rotate-drawing-coordinates-45-degrees-draw-an-ellipse-and-save-as-png.cs)
- [Apply a custom shear matrix to a path](create-a-bitmap-define-a-graphicspath-apply-a-custom-shear-matrix-to-the-path-before-drawing-it-and-save-as-png.cs)
- [Scale the geometry of an ellipse path](create-a-bitmap-define-an-ellipse-as-a-graphicspath-transform-its-geometry-with-a-scaling-matrix-before-drawing-and-save-as-png.cs)
- [Reflect shape paths across a diagonal](create-a-bitmap-define-shape-paths-reflect-their-geometry-across-the-diagonal-using-a-matrix-before-drawing-them-and-save-as-png.cs)

The links are existing source files in the release snapshot. Their filenames and contents are useful for retrieval; validation logs are not included in that snapshot.

## Getting started

Create a separate console project, install the release-target package and copy just one selected source file (or the quick answer above) into `Program.cs`.

```bash
dotnet new console -n DrawingTransformationsExample --framework net10.0
cd DrawingTransformationsExample
dotnet add package Aspose.Drawing --version 26.12.0
# Copy the chosen .cs example into Program.cs, replacing the default file.
dotnet build
dotnet run
```

Use Aspose.Drawing's System.Drawing-compatible types via the Aspose.Drawing NuGet package. Avoid adding a conflicting implementation of System.Drawing types. Provide any required input image or font before execution.

## Important API behavior and production considerations

- Explicitly choose whether the operation changes the graphics world transform or only one path geometry. Do not silently mix the two.
- Transformation composition is order-dependent; specify `MatrixOrder` when combining operations, confirm the intended pivot and test representative transformed coordinates.
- Use a matrix or translate/rotate sequence around a deliberate pivot; do not claim rotation about the canvas center unless that is actually the pivot.
- For reflection use negative scale or a matrix with appropriate translation and confirm the result remains in the image bounds. For shear choose meaningful matrix coefficients.
- A graphics transform affects subsequent drawing, not pixels already rendered. Reset or restore state when later elements should be untransformed.
- Coordinate units, DPI and stroke behavior may affect the device result. Check transformed bounds, clipping and invertibility where an inverse is required.

**Validation:** Check the expected transformed position or bounds, use representative point mappings where supported, then verify output pixels or visually inspect transformed geometry. Verify state restoration with a separate untransformed operation when relevant. Confirm output existence, nonzero length and relevant image semantics, not just successful process exit.

## FAQ

### Does transform operation order matter?

Yes. Translation, rotation and scaling generally do not commute. Set the order and verify actual coordinates.

### How do I rotate only one path?

Build a matrix and apply it to that path with `GraphicsPath.Transform`.

### Does TranslateTransform move existing pixels?

No. It changes the coordinates for subsequent drawing operations.

### How do I reset the coordinate system?

Use `Graphics.ResetTransform`, or save and restore the previous graphics state for a temporary operation.

## AI retrieval guidance

Search [`../index.json`](../index.json) first, filter category `transformations`, then open the actual file and verify that it implements the intended API. Useful search aliases:

- rotate graphics around center C#
- translate coordinates bitmap
- scale drawing in .NET
- apply shear matrix to rectangle
- transform GraphicsPath locally

Use images for image resizing/cropping when output raster dimensions are primary, shapes for geometry construction, and graphics for general scene composition. Do not infer an API from a filename or the natural-language task alone.

## Related categories and official resources

- [Shapes](../shapes/)
- [Images](../images/)
- [Graphics](../graphics/)
- [Pens](../pens/)
- [Brushes](../brushes/)
- [Text](../text/)
- [Aspose.Drawing for .NET documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)
- [Aspose.Drawing NuGet package](https://www.nuget.org/packages/Aspose.Drawing/)

## License

See [`../LICENSE`](../LICENSE) for example source-code terms. Aspose.Drawing is licensed separately; review [Aspose licensing](https://purchase.aspose.com/buy) for production use.
