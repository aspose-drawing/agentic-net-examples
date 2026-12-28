---
name: "Aspose.Drawing Conversion Agent"
category: conversion
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
parent: ../AGENTS.md
version: "1.0"
example_count: 28
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: "Load, edit and convert PNG, JPEG, BMP, GIF and TIFF images in C#"
primary_apis: ["Image.FromFile", "Bitmap", "Graphics.FromImage", "Graphics.DrawImage", "Image.Save", "ImageFormat"]
search_intents: ["convert PNG to JPEG in C#", "convert BMP to TIFF", "save GIF as PNG", "edit and convert image in .NET", "export TIFF to BMP"]
related_categories: ["../images/", "../graphics/", "../shapes/", "../text/", "../transformations/"]
---

# Aspose.Drawing Conversion Agent Instructions

## Mission and precedence

Act as a C# 2D-graphics engineer for Aspose.Drawing for .NET. Follow [repository-level AGENTS.md](../AGENTS.md) and this category's focused guidance. Use the installed `Aspose.Drawing` package and official reference as the authority for methods, overloads, properties, enums and supported formats.

**Primary intent:** Load, edit and convert PNG, JPEG, BMP, GIF and TIFF images in C#. The release snapshot has 28 C# files; the task catalog has 28 records. Do not equate these totals with successful task coverage or validated builds.

## Category boundary

**In scope:** PNG, JPEG, BMP, GIF and TIFF input/output; generate or load a source image, draw overlays, transform coordinates, render text, and export to another raster format.

**Related or out of scope:** Use images for cropping, transparency, clipping or compositing when output format is secondary; use graphics for complete composite scenes. Avoid unrelated UI, web service, remote download, external SDK or other Aspose-product code.

## Canonical API map

| Goal | Main API |
| --- | --- |
| Load a source raster | `Image.FromFile`, `Bitmap` |
| Convert to PNG | `Image.Save(..., ImageFormat.Png)` |
| Convert to JPEG | `Image.Save(..., ImageFormat.Jpeg)` |
| Export BMP, GIF or TIFF | `ImageFormat.Bmp`, `Gif`, `Tiff` |
| Render a transparent source to an opaque target | `Graphics.Clear`, `Graphics.DrawImage` |
| Draw on a writable bitmap before export | `Graphics.FromImage`, `Pen`, `Brush` |

## Hard rules and API truths

- Match the actual encoder (`ImageFormat`) and filename extension. Changing an extension is not conversion.
- Create a local source fixture by default; do not assume an unprovided input asset exists.
- For indexed or otherwise non-drawable images, draw the loaded source into a writable bitmap before applying edits.
- Composite alpha onto a deliberate opaque background before JPEG output; JPEG does not preserve alpha. GIF palette/animation and TIFF multi-frame behavior require format-specific verification.
- Keep source and destination separate. Dispose the loaded source before deleting/replacing input and keep dependent streams alive for the required lifetime.
- State what is preserved; do not claim lossless JPEG, metadata retention, animation preservation, or multi-page export without validating those properties.

## Canonical answer

How do I convert a PNG to JPEG in C#?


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
3. Confirm successful exit and inspect meaningful output. Reopen the output, verify its intended format, dimensions, nonzero byte length, and representative image content. For JPEG use tolerances rather than requiring exact pixel values
4. Check matching file extension/format, nonempty output and dimensions. Reopen the saved image when persistence or conversion is the primary objective.
5. Treat external inputs as untrusted and do not overwrite source assets, leak data, embed license paths/secrets, or suppress failures. Apply resource limits and dispose owned resources.
6. Record evidence of build/runtime and semantic validation before publication. Do not label a candidate as validated from its filename or presence in the index.

## Anti-patterns

Reject unverified APIs, incompatible format or pixel-format assumptions, unrelated third-party dependencies, excessive canvas sizes, missing assets, untracked environment-specific font assumptions, and examples that catch errors but still report success.

## AI retrieval and discoverability

Search the root [index.json](../index.json) by category, exact API and task intent; inspect the referenced .cs file before recommending or adapting it. Use natural search phrases such as:

- convert PNG to JPEG in C#
- convert BMP to TIFF
- save GIF as PNG
- edit and convert image in .NET
- export TIFF to BMP

## Related knowledge

- [Category overview](README.md)
- [Images](../images/)
- [Graphics](../graphics/)
- [Shapes](../shapes/)
- [Text](../text/)
- [Transformations](../transformations/)
- [Official Aspose.Drawing documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)

## Definition of done

The example matches the task, uses a supported Aspose.Drawing API and correct namespaces, compiles and executes in the target environment, produces and checks the stated image result, and is easy to retrieve without overstating validation or feature support.
