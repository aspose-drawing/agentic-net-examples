---
name: "Aspose.Drawing Shapes Agent"
category: shapes
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
parent: ../AGENTS.md
version: "1.0"
example_count: 104
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: "Render rectangles, ellipses, polygons, arcs, cubic Bézier curves and complex graphics paths"
primary_apis: ["Graphics.DrawRectangle", "Graphics.DrawEllipse", "Graphics.DrawPolygon", "Graphics.DrawArc", "Graphics.DrawBezier", "Graphics.DrawBeziers", "Graphics.DrawCurve", "GraphicsPath", "Graphics.DrawPath", "Graphics.FillPath"]
search_intents: ["draw a polygon in C#", "draw arc in bitmap", "draw cubic Bézier curve .NET", "create closed GraphicsPath", "fill a geometric shape"]
related_categories: ["../pens/", "../brushes/", "../transformations/", "../graphics/", "../images/"]
---

# Aspose.Drawing Shapes Agent Instructions

## Mission and precedence

Act as a C# 2D-graphics engineer for Aspose.Drawing for .NET. Follow [repository-level AGENTS.md](../AGENTS.md) and this category's focused guidance. Use the installed `Aspose.Drawing` package and official reference as the authority for methods, overloads, properties, enums and supported formats.

**Primary intent:** Render rectangles, ellipses, polygons, arcs, cubic Bézier curves and complex graphics paths. The release snapshot has 104 C# files; the task catalog has 104 records. Do not equate these totals with successful task coverage or validated builds.

## Category boundary

**In scope:** Basic primitives, polygons, arcs, cardinal splines, cubic Bézier curves, path segments and figures, closed paths and filled regions.

**Related or out of scope:** Use pens for primarily stroke styles, brushes for fill effects, transformations for coordinate mapping, and graphics for a full layered scene. Avoid unrelated UI, web service, remote download, external SDK or other Aspose-product code.

## Canonical API map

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

## Hard rules and API truths

- Select the smallest shape-specific method; circles use equal width and height in ellipse methods. Geometry dimensions must be positive and inside intended bounds.
- An arc specifies start and sweep angles in degrees; geometry follows the bounding ellipse. An arc is not inherently a filled pie.
- A cubic Bézier segment contains a start point, two control points and an endpoint. For connected `DrawBeziers` input the point count is 1 + 3n, with n at least 1.
- Close figures when an explicitly closed shape is intended; avoid unintended joins between independent figures by using `StartFigure` as appropriate.
- Use `FillPath` or `FillPolygon` for closed/interior geometry and `DrawPath` or `DrawPolygon` for its outline. Choose fill rules deliberately for self-intersections/holes.
- Make sure stroke width, antialiasing and transforms do not clip intended geometry; verify meaningful shape bounds.

## Canonical answer

How do I draw a filled polygon with an outline in C#?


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
3. Confirm successful exit and inspect meaningful output. Check interior and exterior samples for closed filled shapes, expected endpoints and bounds for curves, and visual output for complex paths. Verify Bézier point array length before drawing.
4. Check matching file extension/format, nonempty output and dimensions. Reopen the saved image when persistence or conversion is the primary objective.
5. Treat external inputs as untrusted and do not overwrite source assets, leak data, embed license paths/secrets, or suppress failures. Apply resource limits and dispose owned resources.
6. Record evidence of build/runtime and semantic validation before publication. Do not label a candidate as validated from its filename or presence in the index.

## Anti-patterns

Reject unverified APIs, incompatible format or pixel-format assumptions, unrelated third-party dependencies, excessive canvas sizes, missing assets, untracked environment-specific font assumptions, and examples that catch errors but still report success.

## AI retrieval and discoverability

Search the root [index.json](../index.json) by category, exact API and task intent; inspect the referenced .cs file before recommending or adapting it. Use natural search phrases such as:

- draw a polygon in C#
- draw arc in bitmap
- draw cubic Bézier curve .NET
- create closed GraphicsPath
- fill a geometric shape

## Related knowledge

- [Category overview](README.md)
- [Pens](../pens/)
- [Brushes](../brushes/)
- [Transformations](../transformations/)
- [Graphics](../graphics/)
- [Images](../images/)
- [Official Aspose.Drawing documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)

## Definition of done

The example matches the task, uses a supported Aspose.Drawing API and correct namespaces, compiles and executes in the target environment, produces and checks the stated image result, and is easy to retrieve without overstating validation or feature support.
