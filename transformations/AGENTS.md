---
name: "Aspose.Drawing Transformations Agent"
category: transformations
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
parent: ../AGENTS.md
version: "1.0"
example_count: 75
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: "Apply global coordinate transformations or local path geometry transformations to 2D graphics"
primary_apis: ["Graphics.TranslateTransform", "Graphics.RotateTransform", "Graphics.ScaleTransform", "Graphics.Transform", "Graphics.ResetTransform", "Matrix", "MatrixOrder", "GraphicsPath.Transform"]
search_intents: ["rotate graphics around center C#", "translate coordinates bitmap", "scale drawing in .NET", "apply shear matrix to rectangle", "transform GraphicsPath locally"]
related_categories: ["../shapes/", "../images/", "../graphics/", "../pens/", "../brushes/", "../text/"]
---

# Aspose.Drawing Transformations Agent Instructions

## Mission and precedence

Act as a C# 2D-graphics engineer for Aspose.Drawing for .NET. Follow [repository-level AGENTS.md](../AGENTS.md) and this category's focused guidance. Use the installed `Aspose.Drawing` package and official reference as the authority for methods, overloads, properties, enums and supported formats.

**Primary intent:** Apply global coordinate transformations or local path geometry transformations to 2D graphics. The release snapshot has 75 C# files; the task catalog has 76 records. Do not equate these totals with successful task coverage or validated builds.

## Category boundary

**In scope:** Affine transformations, translation, rotation, scaling, reflection, shear, matrix composition, coordinate units, global graphics state and local path transformations.

**Related or out of scope:** Use images for image resizing/cropping when output raster dimensions are primary, shapes for geometry construction, and graphics for general scene composition. Avoid unrelated UI, web service, remote download, external SDK or other Aspose-product code.

## Canonical API map

| Goal | Main API |
| --- | --- |
| Move the origin | `Graphics.TranslateTransform` |
| Rotate coordinates | `Graphics.RotateTransform` |
| Scale coordinates | `Graphics.ScaleTransform` |
| Combine or set affine transforms | `Matrix`, `Graphics.Transform`, `MatrixOrder` |
| Apply shear or reflection | `Matrix` with explicit coefficients, or verified matrix operations |
| Transform one geometry only | `GraphicsPath.Transform` |
| Restore global coordinates | `Graphics.ResetTransform`, `Graphics.Save`, `Graphics.Restore` |

## Hard rules and API truths

- Explicitly choose whether the operation changes the graphics world transform or only one path geometry. Do not silently mix the two.
- Transformation composition is order-dependent; specify `MatrixOrder` when combining operations, confirm the intended pivot and test representative transformed coordinates.
- Use a matrix or translate/rotate sequence around a deliberate pivot; do not claim rotation about the canvas center unless that is actually the pivot.
- For reflection use negative scale or a matrix with appropriate translation and confirm the result remains in the image bounds. For shear choose meaningful matrix coefficients.
- A graphics transform affects subsequent drawing, not pixels already rendered. Reset or restore state when later elements should be untransformed.
- Coordinate units, DPI and stroke behavior may affect the device result. Check transformed bounds, clipping and invertibility where an inverse is required.

## Canonical answer

How do I translate a rectangle to a new position in C#?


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
3. Confirm successful exit and inspect meaningful output. Check the expected transformed position or bounds, use representative point mappings where supported, then verify output pixels or visually inspect transformed geometry. Verify state restoration with a separate untransformed operation when relevant.
4. Check matching file extension/format, nonempty output and dimensions. Reopen the saved image when persistence or conversion is the primary objective.
5. Treat external inputs as untrusted and do not overwrite source assets, leak data, embed license paths/secrets, or suppress failures. Apply resource limits and dispose owned resources.
6. Record evidence of build/runtime and semantic validation before publication. Do not label a candidate as validated from its filename or presence in the index.

## Anti-patterns

Reject unverified APIs, incompatible format or pixel-format assumptions, unrelated third-party dependencies, excessive canvas sizes, missing assets, untracked environment-specific font assumptions, and examples that catch errors but still report success.

## AI retrieval and discoverability

Search the root [index.json](../index.json) by category, exact API and task intent; inspect the referenced .cs file before recommending or adapting it. Use natural search phrases such as:

- rotate graphics around center C#
- translate coordinates bitmap
- scale drawing in .NET
- apply shear matrix to rectangle
- transform GraphicsPath locally

## Related knowledge

- [Category overview](README.md)
- [Shapes](../shapes/)
- [Images](../images/)
- [Graphics](../graphics/)
- [Pens](../pens/)
- [Brushes](../brushes/)
- [Text](../text/)
- [Official Aspose.Drawing documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)

## Definition of done

The example matches the task, uses a supported Aspose.Drawing API and correct namespaces, compiles and executes in the target environment, produces and checks the stated image result, and is easy to retrieve without overstating validation or feature support.
