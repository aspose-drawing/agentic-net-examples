---
name: "Aspose.Drawing Text Agent"
category: text
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
parent: ../AGENTS.md
version: "1.0"
example_count: 63
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: "Draw strings, choose installed fonts, set text rendering hints, measure and lay out text on bitmap images"
primary_apis: ["Font", "FontFamily", "InstalledFontCollection", "FontStyle", "Graphics.DrawString", "Graphics.MeasureString", "StringFormat", "TextRenderingHint"]
search_intents: ["draw text on bitmap C#", "measure string width Aspose.Drawing", "center text on image", "render bold and italic fonts", "anti alias text in .NET"]
related_categories: ["../graphics/", "../brushes/", "../images/", "../transformations/", "../shapes/"]
---

# Aspose.Drawing Text Agent Instructions

## Mission and precedence

Act as a C# 2D-graphics engineer for Aspose.Drawing for .NET. Follow [repository-level AGENTS.md](../AGENTS.md) and this category's focused guidance. Use the installed `Aspose.Drawing` package and official reference as the authority for methods, overloads, properties, enums and supported formats.

**Primary intent:** Draw strings, choose installed fonts, set text rendering hints, measure and lay out text on bitmap images. The release snapshot has 63 C# files; the task catalog has 64 records. Do not equate these totals with successful task coverage or validated builds.

## Category boundary

**In scope:** Font family, size and style, text rendering hints, multiline layout, font enumeration, alignment, measurements, multiple text runs and text over an existing image.

**Related or out of scope:** Use graphics for full layouts featuring several element types, images for transparency/clipping, and transformations for rotations or scaling as the primary result. Avoid unrelated UI, web service, remote download, external SDK or other Aspose-product code.

## Canonical API map

| Goal | Main API |
| --- | --- |
| Draw text | `Graphics.DrawString`, `Font`, `Brush` |
| Choose installed font | `InstalledFontCollection`, `FontFamily` |
| Bold and italic | `FontStyle.Bold`, `FontStyle.Italic` |
| Measure label or paragraph | `Graphics.MeasureString` |
| Text alignment | `StringFormat.Alignment`, `LineAlignment` |
| Control text antialiasing | `Graphics.TextRenderingHint` |
| Render styled text runs | separate `DrawString` calls with measured positions |

## Hard rules and API truths

- Verify font availability and support for the requested style at runtime. Use a documented fallback or clearly report missing font resources.
- Use the same font, formatting, graphics context and layout settings to measure and render when measured positions are used.
- Use a layout rectangle and `StringFormat` for alignment or multiline text. Avoid approximating width as character count times font size.
- For mixed styles or colors, draw separate runs and compute their positions deliberately; do not claim rich-text shaping support from individual DrawString calls.
- Choose `TextRenderingHint` for glyph rendering; geometric smoothing alone does not guarantee text antialiasing. Avoid pixel-identical assumptions across fonts/platforms.
- Dispose owned fonts, brushes and formatting objects. Make the expected text exact and keep sample text non-sensitive.

## Canonical answer

How do I center text on a bitmap in C#?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
const string output = "centered-text.png";
using Bitmap bitmap = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
using (Graphics graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
    // Select a font family installed on the target machine.
    using Font font = new Font(FontFamily.GenericSansSerif, 24, FontStyle.Bold);
    using SolidBrush brush = new SolidBrush(Color.Navy);
    using StringFormat format = new StringFormat();
    format.Alignment = StringAlignment.Center;
    format.LineAlignment = StringAlignment.Center;
    graphics.DrawString("Drawing Demo", font, brush,
        new RectangleF(0, 0, bitmap.Width, bitmap.Height), format);
}

bitmap.Save(output, ImageFormat.Png);
if (!File.Exists(output) || new FileInfo(output).Length == 0)
    throw new InvalidOperationException("PNG output was not created.");

Console.WriteLine($"Created {output} ({bitmap.Width} x {bitmap.Height}).");
```


**Expected result:** A 320 × 240 PNG showing the centered navy text “Drawing Demo”. Exact glyph appearance depends on available fonts and the runtime.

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
3. Confirm successful exit and inspect meaningful output. Verify that the intended string is drawn within the layout rectangle, measured sizes are finite and fit, and the output is nonempty. Inspect glyphs and alignment visually with the exact font environment used for validation.
4. Check matching file extension/format, nonempty output and dimensions. Reopen the saved image when persistence or conversion is the primary objective.
5. Treat external inputs as untrusted and do not overwrite source assets, leak data, embed license paths/secrets, or suppress failures. Apply resource limits and dispose owned resources.
6. Record evidence of build/runtime and semantic validation before publication. Do not label a candidate as validated from its filename or presence in the index.

## Anti-patterns

Reject unverified APIs, incompatible format or pixel-format assumptions, unrelated third-party dependencies, excessive canvas sizes, missing assets, untracked environment-specific font assumptions, and examples that catch errors but still report success.

## AI retrieval and discoverability

Search the root [index.json](../index.json) by category, exact API and task intent; inspect the referenced .cs file before recommending or adapting it. Use natural search phrases such as:

- draw text on bitmap C#
- measure string width Aspose.Drawing
- center text on image
- render bold and italic fonts
- anti alias text in .NET

## Related knowledge

- [Category overview](README.md)
- [Graphics](../graphics/)
- [Brushes](../brushes/)
- [Images](../images/)
- [Transformations](../transformations/)
- [Shapes](../shapes/)
- [Official Aspose.Drawing documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)

## Definition of done

The example matches the task, uses a supported Aspose.Drawing API and correct namespaces, compiles and executes in the target environment, produces and checks the stated image result, and is easy to retrieve without overstating validation or feature support.
