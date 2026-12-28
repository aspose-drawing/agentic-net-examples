---
title: "Draw Geometric Shapes, Curves and Paths in C# with Aspose.Drawing for .NET"
description: "Render rectangles, ellipses, polygons, arcs, cubic Bézier curves and complex graphics paths."
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
category: shapes
language: C#
framework: net10.0
example_count: 104
last_reviewed: 2026-12-28
last_updated: 2026-12-28
---

# Draw Geometric Shapes, Curves and Paths in C# with Aspose.Drawing for .NET

Use the shape-specific `Graphics.Draw*` or `Graphics.Fill*` method for primitives; combine connected segments inside a `GraphicsPath` for geometry that needs one path. The `shapes` category contains 104 standalone C# source examples in the `release/26.12.0` snapshot.

| Repository fact | Value |
| --- | --- |
| Package | `Aspose.Drawing` 26.12.0 (release target) |
| Target framework | `net10.0` |
| Example files | 104 |
| Task catalog records | 104 |
| Primary APIs | `Graphics.DrawRectangle`, `Graphics.DrawEllipse`, `Graphics.DrawPolygon`, `Graphics.DrawArc`, `Graphics.DrawBezier`, `Graphics.DrawBeziers`, `Graphics.DrawCurve`, `GraphicsPath`, `Graphics.DrawPath`, `Graphics.FillPath` |
| Agent guidance | [`AGENTS.md`](AGENTS.md) |
| Example catalog | [`../index.json`](../index.json) |

Example counts are from the supplied source ZIP; task counts are from the supplied V4 task catalog. A task count is not proof that a matching source file was generated.

## Quick answer: How do I draw a filled polygon with an outline in C#?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

const string output = "filled-triangle.png";
using Bitmap bitmap = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
using (Graphics graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    Point[] vertices =
    {
        new Point(160, 30), new Point(285, 200), new Point(35, 200)
    };
    using SolidBrush brush = new SolidBrush(Color.Gold);
    using Pen pen = new Pen(Color.Navy, 3);
    graphics.FillPolygon(brush, vertices);
    graphics.DrawPolygon(pen, vertices);
}
if (bitmap.GetPixel(160, 150).ToArgb() != Color.Gold.ToArgb())
    throw new InvalidOperationException("Triangle fill was not drawn.");
bitmap.Save(output, ImageFormat.Png);
if (!File.Exists(output) || new FileInfo(output).Length == 0)
    throw new InvalidOperationException("PNG output was not created.");

Console.WriteLine($"Created {output} ({bitmap.Width} x {bitmap.Height}).");
```

**Expected result:** A 320 × 240 PNG showing a gold triangle with a navy outline.

This is a reference implementation for a standalone console project with Aspose.Drawing installed. Compile and run it in the target environment before reuse; the snippets were not executed during this documentation preparation.

## Choose the right API

| Goal | Main API |
| --- | --- |
| Rectangles/circles/ellipses | `Graphics.DrawRectangle`, `Graphics.DrawEllipse` |
| Polygon outline or fill | `Graphics.DrawPolygon`, `Graphics.FillPolygon` |
| Arc | `Graphics.DrawArc` |
| One cubic Bézier segment | `Graphics.DrawBezier` |
| Connected cubic Bézier segments | `Graphics.DrawBeziers` (1 + 3n points) |
| Cardinal spline | `Graphics.DrawCurve`, `DrawClosedCurve` |
| Composite geometry | `GraphicsPath.AddLine`, `AddArc`, `AddBezier`, `CloseFigure` |
| Draw or fill a path | `Graphics.DrawPath`, `Graphics.FillPath` |

## Featured examples

- [Fill and outline a polygon](add-a-filled-polygon-configure-its-pen-and-brush-render-and-store-the-image-as-png.cs)
- [Draw rectangles and ellipses](add-rectangles-and-ellipses-to-the-canvas-then-save-the-composition-as-png.cs)
- [Build a triangular path from lines](build-a-path-forming-a-triangle-by-joining-lines-render-it-with-a-pen-and-save-as-png.cs)
- [Draw a 120-degree arc](create-a-500x250-bitmap-draw-an-arc-spanning-120-degrees-with-drawarc-and-save-as-png.cs)
- [Combine lines, arcs and Bézier curves in one path](create-a-500x500-bitmap-draw-lines-arcs-and-bezier-curves-with-drawpath-and-save-as-png.cs)
- [Draw a connected cubic Bézier spiral](create-a-560x560-bitmap-approximate-a-spiral-with-connected-cubic-bezier-segments-using-a-valid-drawbeziers-point-array-and-save-as-png.cs)

The links are existing source files in the release snapshot. Their filenames and contents are useful for retrieval; validation logs are not included in that snapshot.

## Getting started

Create a separate console project, install the release-target package and copy just one selected source file (or the quick answer above) into `Program.cs`.

```bash
dotnet new console -n DrawingShapesExample --framework net10.0
cd DrawingShapesExample
dotnet add package Aspose.Drawing --version 26.12.0
# Copy the chosen .cs example into Program.cs, replacing the default file.
dotnet build
dotnet run
```

Use Aspose.Drawing's System.Drawing-compatible types via the Aspose.Drawing NuGet package. Avoid adding a conflicting implementation of System.Drawing types. Provide any required input image or font before execution.

## Important API behavior and production considerations

- Select the smallest shape-specific method; circles use equal width and height in ellipse methods. Geometry dimensions must be positive and inside intended bounds.
- An arc specifies start and sweep angles in degrees; geometry follows the bounding ellipse. An arc is not inherently a filled pie.
- A cubic Bézier segment contains a start point, two control points and an endpoint. For connected `DrawBeziers` input the point count is 1 + 3n, with n at least 1.
- Close figures when an explicitly closed shape is intended; avoid unintended joins between independent figures by using `StartFigure` as appropriate.
- Use `FillPath` or `FillPolygon` for closed/interior geometry and `DrawPath` or `DrawPolygon` for its outline. Choose fill rules deliberately for self-intersections/holes.
- Make sure stroke width, antialiasing and transforms do not clip intended geometry; verify meaningful shape bounds.

**Validation:** Check interior and exterior samples for closed filled shapes, expected endpoints and bounds for curves, and visual output for complex paths. Verify Bézier point array length before drawing. Confirm output existence, nonzero length and relevant image semantics, not just successful process exit.

## FAQ

### How do I draw a circle?

Use `DrawEllipse` with equal width and height.

### How many points does DrawBeziers need?

For n connected cubic segments, supply 1 + 3n points: initial start, then two control points and one endpoint per segment.

### How do I create a closed complex shape?

Join segments in `GraphicsPath`, call `CloseFigure`, then draw or fill it.

### What is the difference between an arc and a pie?

An arc is a curve along an ellipse; a pie includes radial edges and can be filled.

## AI retrieval guidance

Search [`../index.json`](../index.json) first, filter category `shapes`, then open the actual file and verify that it implements the intended API. Useful search aliases:

- draw a polygon in C#
- draw arc in bitmap
- draw cubic Bézier curve .NET
- create closed GraphicsPath
- fill a geometric shape

Use pens for primarily stroke styles, brushes for fill effects, transformations for coordinate mapping, and graphics for a full layered scene. Do not infer an API from a filename or the natural-language task alone.

## Related categories and official resources

- [Pens](../pens/)
- [Brushes](../brushes/)
- [Transformations](../transformations/)
- [Graphics](../graphics/)
- [Images](../images/)
- [Aspose.Drawing for .NET documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)
- [Aspose.Drawing NuGet package](https://www.nuget.org/packages/Aspose.Drawing/)

## License

See [`../LICENSE`](../LICENSE) for example source-code terms. Aspose.Drawing is licensed separately; review [Aspose licensing](https://purchase.aspose.com/buy) for production use.
