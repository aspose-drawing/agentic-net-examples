---
name: "Aspose.Drawing Brushes Agent"
category: brushes
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
parent: ../AGENTS.md
version: "1.0"
example_count: 149
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: "Fill geometric shapes, paths and regions with solid colors and gradients in C#"
primary_apis: ["SolidBrush", "LinearGradientBrush", "PathGradientBrush", "Graphics.FillRectangle", "Graphics.FillEllipse", "Graphics.FillPolygon", "Graphics.FillPath", "Graphics.FillRegion"]
search_intents: ["fill a rectangle in C#", "create a linear gradient bitmap", "fill a polygon with color", "fill rounded rectangle path", "draw overlapping transparent shapes"]
related_categories: ["../shapes/", "../pens/", "../images/", "../transformations/", "../graphics/"]
---

# Aspose.Drawing Brushes Agent Instructions

## Mission and precedence

Act as a C# 2D-graphics engineer for Aspose.Drawing for .NET. Follow [repository-level AGENTS.md](../AGENTS.md) and this category's focused guidance. Use the installed `Aspose.Drawing` package and official reference as the authority for methods, overloads, properties, enums and supported formats.

**Primary intent:** Fill geometric shapes, paths and regions with solid colors and gradients in C#. The release snapshot has 149 C# files; the task catalog has 152 records. Do not equate these totals with successful task coverage or validated builds.

## Category boundary

**In scope:** Solid fills, alpha colors, linear and path gradients, brush-based backgrounds, shape/region/path fills, clipping and brush placement under coordinate transforms.

**Related or out of scope:** Use shapes when geometry construction is the focus, pens when the primary goal is stroke styling, and transformations when coordinate changes are the main result. Avoid unrelated UI, web service, remote download, external SDK or other Aspose-product code.

## Canonical API map

| Goal | Main API |
| --- | --- |
| Uniform background or shape fill | `SolidBrush`, `Graphics.FillRectangle`, `Graphics.FillEllipse` |
| Directional color transition | `LinearGradientBrush`, `LinearGradientMode` |
| Center-to-boundary gradient | `PathGradientBrush`, `CenterColor`, `SurroundColors` |
| Fill an enclosed outline | `GraphicsPath`, `Graphics.FillPath` |
| Fill a defined region | `Region`, `Graphics.FillRegion` |
| Limit the paint area | `Graphics.SetClip` |

## Hard rules and API truths

- Choose a brush based on the desired fill: solid, linear, or path gradient. Use hatch or texture brushes only when the task and installed API warrant them; do not infer coverage from their availability.
- Define a positive, non-empty gradient rectangle or a valid closed path; keep fill bounds and brush coordinates deliberate.
- Set alpha explicitly with `Color.FromArgb` when required and use an alpha-capable surface for transparent output.
- For path gradients, provide a valid boundary and valid surrounding colors for the chosen overload.
- Use `FillPath` rather than inventing a dedicated rounded-rectangle fill API. Construct the rounded path explicitly.
- Separate fill from the outline: draw with a `Pen` after filling when the outline is required. Dispose brushes, paths and regions after use.

## Canonical answer

How do I fill a rectangle with a linear gradient in C#?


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
3. Confirm successful exit and inspect meaningful output. Verify image dimensions, an unchanged background pixel, and interior samples that demonstrate the expected fill. For gradients, compare separated interior samples and allow for interpolation rather than assuming exact boundary pixels.
4. Check matching file extension/format, nonempty output and dimensions. Reopen the saved image when persistence or conversion is the primary objective.
5. Treat external inputs as untrusted and do not overwrite source assets, leak data, embed license paths/secrets, or suppress failures. Apply resource limits and dispose owned resources.
6. Record evidence of build/runtime and semantic validation before publication. Do not label a candidate as validated from its filename or presence in the index.

## Anti-patterns

Reject unverified APIs, incompatible format or pixel-format assumptions, unrelated third-party dependencies, excessive canvas sizes, missing assets, untracked environment-specific font assumptions, and examples that catch errors but still report success.

## AI retrieval and discoverability

Search the root [index.json](../index.json) by category, exact API and task intent; inspect the referenced .cs file before recommending or adapting it. Use natural search phrases such as:

- fill a rectangle in C#
- create a linear gradient bitmap
- fill a polygon with color
- fill rounded rectangle path
- draw overlapping transparent shapes

## Related knowledge

- [Category overview](README.md)
- [Shapes](../shapes/)
- [Pens](../pens/)
- [Images](../images/)
- [Transformations](../transformations/)
- [Graphics](../graphics/)
- [Official Aspose.Drawing documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)

## Definition of done

The example matches the task, uses a supported Aspose.Drawing API and correct namespaces, compiles and executes in the target environment, produces and checks the stated image result, and is easy to retrieve without overstating validation or feature support.
