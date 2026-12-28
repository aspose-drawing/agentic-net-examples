---
title: "Fill Shapes and Draw Gradients in C# with Aspose.Drawing for .NET"
description: "Fill geometric shapes, paths and regions with solid colors and gradients in C#."
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
category: brushes
language: C#
framework: net10.0
example_count: 149
last_reviewed: 2026-12-28
last_updated: 2026-12-28
---

# Fill Shapes and Draw Gradients in C# with Aspose.Drawing for .NET

Use `SolidBrush` for uniform fills, `LinearGradientBrush` for directional gradients and `PathGradientBrush` for gradients that follow a path boundary. The `brushes` category contains 149 standalone C# source examples in the `release/26.12.0` snapshot.

| Repository fact | Value |
| --- | --- |
| Package | `Aspose.Drawing` 26.12.0 (release target) |
| Target framework | `net10.0` |
| Example files | 149 |
| Task catalog records | 152 |
| Primary APIs | `SolidBrush`, `LinearGradientBrush`, `PathGradientBrush`, `Graphics.FillRectangle`, `Graphics.FillEllipse`, `Graphics.FillPolygon`, `Graphics.FillPath`, `Graphics.FillRegion` |
| Agent guidance | [`AGENTS.md`](AGENTS.md) |
| Example catalog | [`../index.json`](../index.json) |

Example counts are from the supplied source ZIP; task counts are from the supplied V4 task catalog. A task count is not proof that a matching source file was generated.

## Quick answer: How do I fill a rectangle with a linear gradient in C#?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
const string output = "gradient-rectangle.png";
using Bitmap bitmap = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
using (Graphics graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    using LinearGradientBrush brush = new LinearGradientBrush(
        new Rectangle(20, 40, 280, 160), Color.RoyalBlue, Color.LightSkyBlue,
        LinearGradientMode.Horizontal);
    graphics.FillRectangle(brush, 20, 40, 280, 160);
}

bitmap.Save(output, ImageFormat.Png);
if (!File.Exists(output) || new FileInfo(output).Length == 0)
    throw new InvalidOperationException("PNG output was not created.");

Console.WriteLine($"Created {output} ({bitmap.Width} x {bitmap.Height}).");
```

**Expected result:** A 320 × 240 PNG with a horizontal blue gradient inside the rectangle and white margins.

This is a reference implementation for a standalone console project with Aspose.Drawing installed. Compile and run it in the target environment before reuse; the snippets were not executed during this documentation preparation.

## Choose the right API

| Goal | Main API |
| --- | --- |
| Uniform background or shape fill | `SolidBrush`, `Graphics.FillRectangle`, `Graphics.FillEllipse` |
| Directional color transition | `LinearGradientBrush`, `LinearGradientMode` |
| Center-to-boundary gradient | `PathGradientBrush`, `CenterColor`, `SurroundColors` |
| Fill an enclosed outline | `GraphicsPath`, `Graphics.FillPath` |
| Fill a defined region | `Region`, `Graphics.FillRegion` |
| Limit the paint area | `Graphics.SetClip` |

## Featured examples

- [Fill an ellipse with a solid brush](apply-a-solid-brush-fill-to-a-shape-render-the-scene-and-save-as-png.cs)
- [Fill a circle with a gradient](create-a-bitmap-apply-a-gradient-brush-to-a-circle-and-save-as-png.cs)
- [Fill a complex region with a gradient](create-a-bitmap-apply-a-gradient-brush-to-a-complex-region-and-save-as-png.cs)
- [Fill a rounded rectangle with a gradient](create-a-bitmap-apply-a-gradient-brush-to-a-rounded-rectangle-and-save-as-png.cs)
- [Fill a rectangle with a linear gradient](create-a-bitmap-fill-a-rectangle-with-a-linear-gradient-brush-and-save-as-png.cs)
- [Combine a rotation and a gradient-filled star](create-a-bitmap-apply-a-rotation-transform-fill-a-star-shape-with-a-gradient-brush-and-save-as-png.cs)

The links are existing source files in the release snapshot. Their filenames and contents are useful for retrieval; validation logs are not included in that snapshot.

## Getting started

Create a separate console project, install the release-target package and copy just one selected source file (or the quick answer above) into `Program.cs`.

```bash
dotnet new console -n DrawingBrushesExample --framework net10.0
cd DrawingBrushesExample
dotnet add package Aspose.Drawing --version 26.12.0
# Copy the chosen .cs example into Program.cs, replacing the default file.
dotnet build
dotnet run
```

Use Aspose.Drawing's System.Drawing-compatible types via the Aspose.Drawing NuGet package. Avoid adding a conflicting implementation of System.Drawing types. Provide any required input image or font before execution.

## Important API behavior and production considerations

- Choose a brush based on the desired fill: solid, linear, or path gradient. Use hatch or texture brushes only when the task and installed API warrant them; do not infer coverage from their availability.
- Define a positive, non-empty gradient rectangle or a valid closed path; keep fill bounds and brush coordinates deliberate.
- Set alpha explicitly with `Color.FromArgb` when required and use an alpha-capable surface for transparent output.
- For path gradients, provide a valid boundary and valid surrounding colors for the chosen overload.
- Use `FillPath` rather than inventing a dedicated rounded-rectangle fill API. Construct the rounded path explicitly.
- Separate fill from the outline: draw with a `Pen` after filling when the outline is required. Dispose brushes, paths and regions after use.

**Validation:** Verify image dimensions, an unchanged background pixel, and interior samples that demonstrate the expected fill. For gradients, compare separated interior samples and allow for interpolation rather than assuming exact boundary pixels. Confirm output existence, nonzero length and relevant image semantics, not just successful process exit.

## FAQ

### Which brush fills an entire area with one color?

Use a `SolidBrush` and the appropriate `Graphics.Fill*` method.

### How do I fill a rounded rectangle?

Construct a closed `GraphicsPath` with lines/arcs and call `Graphics.FillPath`.

### How do I preserve transparency?

Draw onto an alpha-capable bitmap, choose the compositing behavior, and use PNG for the output.

### Can a pen replace a brush?

No. A pen strokes an outline; a brush paints an interior or text.

## AI retrieval guidance

Search [`../index.json`](../index.json) first, filter category `brushes`, then open the actual file and verify that it implements the intended API. Useful search aliases:

- fill a rectangle in C#
- create a linear gradient bitmap
- fill a polygon with color
- fill rounded rectangle path
- draw overlapping transparent shapes

Use shapes when geometry construction is the focus, pens when the primary goal is stroke styling, and transformations when coordinate changes are the main result. Do not infer an API from a filename or the natural-language task alone.

## Related categories and official resources

- [Shapes](../shapes/)
- [Pens](../pens/)
- [Images](../images/)
- [Transformations](../transformations/)
- [Graphics](../graphics/)
- [Aspose.Drawing for .NET documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)
- [Aspose.Drawing NuGet package](https://www.nuget.org/packages/Aspose.Drawing/)

## License

See [`../LICENSE`](../LICENSE) for example source-code terms. Aspose.Drawing is licensed separately; review [Aspose licensing](https://purchase.aspose.com/buy) for production use.
