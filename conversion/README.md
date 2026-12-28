---
title: "Convert Raster Image Formats in C# with Aspose.Drawing for .NET"
description: "Load, edit and convert PNG, JPEG, BMP, GIF and TIFF images in C#."
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
category: conversion
language: C#
framework: net10.0
example_count: 28
last_reviewed: 2026-12-28
last_updated: 2026-12-28
---

# Convert Raster Image Formats in C# with Aspose.Drawing for .NET

Load an image with `Image.FromFile` or `Bitmap`, render onto a writable bitmap when editing is necessary, and save with an explicit `ImageFormat`. This category focuses on conversion with drawing or text overlays. The `conversion` category contains 28 standalone C# source examples in the `release/26.12.0` snapshot.

| Repository fact | Value |
| --- | --- |
| Package | `Aspose.Drawing` 26.12.0 (release target) |
| Target framework | `net10.0` |
| Example files | 28 |
| Task catalog records | 28 |
| Primary APIs | `Image.FromFile`, `Bitmap`, `Graphics.FromImage`, `Graphics.DrawImage`, `Image.Save`, `ImageFormat` |
| Agent guidance | [`AGENTS.md`](AGENTS.md) |
| Example catalog | [`../index.json`](../index.json) |

Example counts are from the supplied source ZIP; task counts are from the supplied V4 task catalog. A task count is not proof that a matching source file was generated.

## Quick answer: How do I convert a PNG to JPEG in C#?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

const string input = "conversion-input.png";
const string output = "converted-image.jpg";
using (Bitmap source = new Bitmap(320, 240, PixelFormat.Format32bppArgb))
{
    using (Graphics graphics = Graphics.FromImage(source))
    {
        graphics.Clear(Color.White);
        using SolidBrush brush = new SolidBrush(Color.RoyalBlue);
        graphics.FillEllipse(brush, 50, 40, 220, 160);
    }
    source.Save(input, ImageFormat.Png);
}
using (Image source = Image.FromFile(input))
using (Bitmap destination = new Bitmap(source.Width, source.Height,
    PixelFormat.Format24bppRgb))
{
    using (Graphics graphics = Graphics.FromImage(destination))
    {
        graphics.Clear(Color.White);
        graphics.DrawImage(source, 0, 0, source.Width, source.Height);
    }
    destination.Save(output, ImageFormat.Jpeg);
}
using Image decoded = Image.FromFile(output);
if (new FileInfo(output).Length == 0 || decoded.Width != 320 || decoded.Height != 240)
    throw new InvalidOperationException("JPEG output is invalid.");
Console.WriteLine($"Converted {input} to {output} (320 x 240).");
```

**Expected result:** A generated 320 × 240 PNG is converted into a JPEG of the same dimensions, with a white background and blue ellipse.

This is a reference implementation for a standalone console project with Aspose.Drawing installed. Compile and run it in the target environment before reuse; the snippets were not executed during this documentation preparation.

## Choose the right API

| Goal | Main API |
| --- | --- |
| Load a source raster | `Image.FromFile`, `Bitmap` |
| Convert to PNG | `Image.Save(..., ImageFormat.Png)` |
| Convert to JPEG | `Image.Save(..., ImageFormat.Jpeg)` |
| Export BMP, GIF or TIFF | `ImageFormat.Bmp`, `Gif`, `Tiff` |
| Render a transparent source to an opaque target | `Graphics.Clear`, `Graphics.DrawImage` |
| Draw on a writable bitmap before export | `Graphics.FromImage`, `Pen`, `Brush` |

## Featured examples

- [Load BMP, draw a transformed arc and export TIFF](load-a-bmp-file-set-coordinate-transformations-before-drawing-an-arc-and-export-as-tiff.cs)
- [Render text and a line on BMP, then save PNG](load-a-bmp-graphic-render-text-with-fonts-apply-pen-to-draw-a-line-then-save-as-png.cs)
- [Load GIF, fill a shape and render text to TIFF](load-a-gif-graphic-fill-a-shape-using-brush-objects-render-text-and-save-the-file-as-tiff.cs)
- [Draw a line on JPEG and export PNG](load-a-jpeg-file-apply-a-pen-to-draw-a-line-then-save-the-edited-bitmap-as-png.cs)
- [Draw an arc on PNG and save JPEG](load-a-png-image-draw-an-arc-using-graphicsdrawarc-and-save-the-result-as-jpeg.cs)
- [Transform a TIFF and draw an arc before saving PNG](load-a-tiff-document-perform-coordinate-system-transformations-before-drawing-an-arc-then-save-as-png.cs)

The links are existing source files in the release snapshot. Their filenames and contents are useful for retrieval; validation logs are not included in that snapshot.

## Getting started

Create a separate console project, install the release-target package and copy just one selected source file (or the quick answer above) into `Program.cs`.

```bash
dotnet new console -n DrawingConversionExample --framework net10.0
cd DrawingConversionExample
dotnet add package Aspose.Drawing --version 26.12.0
# Copy the chosen .cs example into Program.cs, replacing the default file.
dotnet build
dotnet run
```

Use Aspose.Drawing's System.Drawing-compatible types via the Aspose.Drawing NuGet package. Avoid adding a conflicting implementation of System.Drawing types. Provide any required input image or font before execution.

## Important API behavior and production considerations

- Match the actual encoder (`ImageFormat`) and filename extension. Changing an extension is not conversion.
- Create a local source fixture by default; do not assume an unprovided input asset exists.
- For indexed or otherwise non-drawable images, draw the loaded source into a writable bitmap before applying edits.
- Composite alpha onto a deliberate opaque background before JPEG output; JPEG does not preserve alpha. GIF palette/animation and TIFF multi-frame behavior require format-specific verification.
- Keep source and destination separate. Dispose the loaded source before deleting/replacing input and keep dependent streams alive for the required lifetime.
- State what is preserved; do not claim lossless JPEG, metadata retention, animation preservation, or multi-page export without validating those properties.

**Validation:** Reopen the output, verify its intended format, dimensions, nonzero byte length, and representative image content. For JPEG use tolerances rather than requiring exact pixel values Confirm output existence, nonzero length and relevant image semantics, not just successful process exit.

## FAQ

### Can I preserve transparent pixels in JPEG?

No. JPEG has no alpha channel; composite the source onto an opaque background first.

### Does renaming a PNG file to .jpg convert it?

No. Use the matching image encoder through `Image.Save` or `Bitmap.Save`.

### Will every GIF or TIFF frame be preserved?

Do not assume it. Verify frame-specific support and output for the installed package.

### Can I convert without editing?

Yes, when the source and target encoder support it. Use an intermediate bitmap when flattening or edits are needed.

## AI retrieval guidance

Search [`../index.json`](../index.json) first, filter category `conversion`, then open the actual file and verify that it implements the intended API. Useful search aliases:

- convert PNG to JPEG in C#
- convert BMP to TIFF
- save GIF as PNG
- edit and convert image in .NET
- export TIFF to BMP

Use images for cropping, transparency, clipping or compositing when output format is secondary; use graphics for complete composite scenes. Do not infer an API from a filename or the natural-language task alone.

## Related categories and official resources

- [Images](../images/)
- [Graphics](../graphics/)
- [Shapes](../shapes/)
- [Text](../text/)
- [Transformations](../transformations/)
- [Aspose.Drawing for .NET documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)
- [Aspose.Drawing NuGet package](https://www.nuget.org/packages/Aspose.Drawing/)

## License

See [`../LICENSE`](../LICENSE) for example source-code terms. Aspose.Drawing is licensed separately; review [Aspose licensing](https://purchase.aspose.com/buy) for production use.
