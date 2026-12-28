---
title: "Render, Measure and Format Text on Images in C# with Aspose.Drawing for .NET"
description: "Draw strings, choose installed fonts, set text rendering hints, measure and lay out text on bitmap images."
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
category: text
language: C#
framework: net10.0
example_count: 63
last_reviewed: 2026-12-28
last_updated: 2026-12-28
---

# Render, Measure and Format Text on Images in C# with Aspose.Drawing for .NET

Create a `Font` and `Brush`, call `Graphics.DrawString`, and use `Graphics.MeasureString` and `StringFormat` to control layout. The `text` category contains 63 standalone C# source examples in the `release/26.12.0` snapshot.

| Repository fact | Value |
| --- | --- |
| Package | `Aspose.Drawing` 26.12.0 (release target) |
| Target framework | `net10.0` |
| Example files | 63 |
| Task catalog records | 64 |
| Primary APIs | `Font`, `FontFamily`, `InstalledFontCollection`, `FontStyle`, `Graphics.DrawString`, `Graphics.MeasureString`, `StringFormat`, `TextRenderingHint` |
| Agent guidance | [`AGENTS.md`](AGENTS.md) |
| Example catalog | [`../index.json`](../index.json) |

Example counts are from the supplied source ZIP; task counts are from the supplied V4 task catalog. A task count is not proof that a matching source file was generated.

## Quick answer: How do I center text on a bitmap in C#?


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

This is a reference implementation for a standalone console project with Aspose.Drawing installed. Compile and run it in the target environment before reuse; the snippets were not executed during this documentation preparation.

## Choose the right API

| Goal | Main API |
| --- | --- |
| Draw text | `Graphics.DrawString`, `Font`, `Brush` |
| Choose installed font | `InstalledFontCollection`, `FontFamily` |
| Bold and italic | `FontStyle.Bold`, `FontStyle.Italic` |
| Measure label or paragraph | `Graphics.MeasureString` |
| Text alignment | `StringFormat.Alignment`, `LineAlignment` |
| Control text antialiasing | `Graphics.TextRenderingHint` |
| Render styled text runs | separate `DrawString` calls with measured positions |

## Featured examples

- [Render antialiased centered text](create-a-350x350-bitmap-render-the-phrase-drawing-demo-with-antialiased-text-and-save-as-png.cs)
- [Render text with AntiAliasGridFit](create-a-600x300-bitmap-set-textrenderinghint-to-antialiasgridfit-before-drawing-hello-world-with-drawstring-and-save-as-png.cs)
- [Choose an installed font](create-a-bitmap-access-installed-fonts-draw-a-string-with-a-selected-system-font-and-save-as-png.cs)
- [Compose separately positioned text runs](create-a-bitmap-compose-a-text-line-from-separately-positioned-drawstring-calls-with-different-fonts-and-styles-and-save-as-png.cs)
- [Draw a multiline paragraph](create-a-bitmap-draw-a-paragraph-with-line-breaks-applying-consistent-formatting-using-drawstring-and-save-as-png.cs)
- [Draw bold text and italic text](create-a-bitmap-draw-bold-text-then-draw-italic-text-below-it-and-save-as-png.cs)

The links are existing source files in the release snapshot. Their filenames and contents are useful for retrieval; validation logs are not included in that snapshot.

## Getting started

Create a separate console project, install the release-target package and copy just one selected source file (or the quick answer above) into `Program.cs`.

```bash
dotnet new console -n DrawingTextExample --framework net10.0
cd DrawingTextExample
dotnet add package Aspose.Drawing --version 26.12.0
# Copy the chosen .cs example into Program.cs, replacing the default file.
dotnet build
dotnet run
```

Use Aspose.Drawing's System.Drawing-compatible types via the Aspose.Drawing NuGet package. Avoid adding a conflicting implementation of System.Drawing types. Provide any required input image or font before execution.

## Important API behavior and production considerations

- Verify font availability and support for the requested style at runtime. Use a documented fallback or clearly report missing font resources.
- Use the same font, formatting, graphics context and layout settings to measure and render when measured positions are used.
- Use a layout rectangle and `StringFormat` for alignment or multiline text. Avoid approximating width as character count times font size.
- For mixed styles or colors, draw separate runs and compute their positions deliberately; do not claim rich-text shaping support from individual DrawString calls.
- Choose `TextRenderingHint` for glyph rendering; geometric smoothing alone does not guarantee text antialiasing. Avoid pixel-identical assumptions across fonts/platforms.
- Dispose owned fonts, brushes and formatting objects. Make the expected text exact and keep sample text non-sensitive.

**Validation:** Verify that the intended string is drawn within the layout rectangle, measured sizes are finite and fit, and the output is nonempty. Inspect glyphs and alignment visually with the exact font environment used for validation. Confirm output existence, nonzero length and relevant image semantics, not just successful process exit.

## FAQ

### How do I draw a string onto an image?

Use `Graphics.DrawString` with a font, brush and location or layout rectangle.

### How do I measure text?

Use `Graphics.MeasureString` with the intended font and layout settings.

### How do I center both horizontally and vertically?

Set `StringFormat.Alignment` and `LineAlignment` to `Center`, and supply a layout rectangle.

### Why does rendering change between Windows and Linux?

Font availability, substitution and rendering configuration can change metrics and glyph appearance.

## AI retrieval guidance

Search [`../index.json`](../index.json) first, filter category `text`, then open the actual file and verify that it implements the intended API. Useful search aliases:

- draw text on bitmap C#
- measure string width Aspose.Drawing
- center text on image
- render bold and italic fonts
- anti alias text in .NET

Use graphics for full layouts featuring several element types, images for transparency/clipping, and transformations for rotations or scaling as the primary result. Do not infer an API from a filename or the natural-language task alone.

## Related categories and official resources

- [Graphics](../graphics/)
- [Brushes](../brushes/)
- [Images](../images/)
- [Transformations](../transformations/)
- [Shapes](../shapes/)
- [Aspose.Drawing for .NET documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)
- [Aspose.Drawing NuGet package](https://www.nuget.org/packages/Aspose.Drawing/)

## License

See [`../LICENSE`](../LICENSE) for example source-code terms. Aspose.Drawing is licensed separately; review [Aspose licensing](https://purchase.aspose.com/buy) for production use.
