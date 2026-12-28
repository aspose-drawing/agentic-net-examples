# Aspose.Drawing Agentic .NET Examples

Aspose.Drawing Agentic .NET Examples is a repository of AI-agent-ready C# examples for **2D graphics rendering**, **programmatic drawing**, and **image creation and processing** with the Aspose.Drawing .NET API. The examples demonstrate how to create bitmaps, draw shapes, render text, work with pens and brushes, transform graphics, and save images in C# without relying on native GDI+.

This repository is designed to provide standalone, executable **agentic AI examples** for .NET developers, Coding Agents, AI Coding Agents, GitHub Copilot, Semantic Kernel, MCP clients, and modern Agent Frameworks. The automated generation workflow is designed to compile, execute, and validate examples before publication.

## Overview

Aspose.Drawing for .NET is a cross-platform 2D graphics library with a System.Drawing-compatible API for creating and rendering graphics in C# and .NET applications. It supports drawing lines, curves, geometric shapes, text, and images onto drawing surfaces and saving raster graphics in formats such as PNG, JPEG, BMP, GIF, and TIFF.

### Common Use Cases

- Create bitmap images programmatically in C#
- Build server-side graphics rendering and image-generation workflows
- Draw lines, rectangles, ellipses, polygons, arcs, and curves
- Fill shapes using solid colors, gradients, textures, and hatch patterns
- Customize pens, line widths, dash styles, and line caps
- Render and measure text using fonts and string formatting
- Load, resize, crop, and save raster images
- Convert images between supported raster formats
- Apply translation, rotation, scaling, and matrix transformations
- Control clipping, transparency, compositing, and anti-aliasing

| Metric | Value |
|---|---|
| Repository Type | Agentic .NET Examples |
| Language | C# |
| Framework | .NET 10.0+ (example target) |
| Product | Aspose.Drawing for .NET |
| Target Release | 26.12.0 |
| C# Example Files | 520 |
| Feature Categories | 8 |
| Validation | Build + Runtime validation workflow |
| AI Ready | Yes |
| AGENTS.md Support | Repository-wide and per-category instructions |
| V4 Task Catalog | 527 task records (separate from the 520 source files) |

---

## For AI Coding Agents

This repository is structured for use by AI Coding Agents, Coding Agents, GitHub Copilot, Semantic Kernel, MCP clients, and Agent Frameworks.

- **[`AGENTS.md`](AGENTS.md)** — repository-wide guidance for API usage, best practices, and drawing-specific recommendations
- **Per-category `AGENTS.md`** — focused guidance inside all eight feature folders
- **[`index.json`](index.json)** — machine-readable catalog of all source examples and metadata
- **[`llms.txt`](llms.txt)** — compact product, category and API retrieval guidance
- **[`openapi.json`](openapi.json) and [`mcp.json`](mcp.json)** — local generator API discovery templates; confirm actual service routes and MCP transport before connecting clients
- **Build and runtime validation** — automated checks for generated examples before publication
- **MCP-compatible structure** — organized for Model Context Protocol retrieval workflows

### Supported AI Development Platforms

- GitHub Copilot
- Semantic Kernel
- Claude Desktop
- Cursor
- Continue.dev
- Windsurf
- OpenAI Agents SDK
- Custom Agent Framework implementations

---

## Repository Structure

| Category | C# files | Focus |
|---|---:|---|
| [brushes](./brushes/) | 149 | Solid fills, gradients, and brush-based rendering |
| [conversion](./conversion/) | 28 | Raster image format conversion and export |
| [graphics](./graphics/) | 17 | Drawing surfaces and composite scenes |
| [images](./images/) | 50 | Bitmap creation, image drawing, and clipping |
| [pens](./pens/) | 34 | Stroke colors, widths, and styles |
| [shapes](./shapes/) | 104 | Geometric primitives and graphics paths |
| [text](./text/) | 63 | Fonts, text layout, and rendering |
| [transformations](./transformations/) | 75 | Translation, rotation, scaling, and coordinate transforms |
| **Total** | **520** | **8 categories** |

Counts reflect the reviewed `release/26.12.0` ZIP snapshot (December 28, 2026). Each category contains C# source examples. Select one example at a time for compilation. The original source ZIP contains no project files or input assets; provide them as needed. The documentation overlay supplies root and category instructions, category README files, and a structured catalog. The provided V4 task CSV contains 527 records; these are task catalog counts, not an independently reconciled set of generated examples.

### Representative Examples

- [Brushes: Apply a solid brush fill to a shape render the scene and save as png](./brushes/apply-a-solid-brush-fill-to-a-shape-render-the-scene-and-save-as-png.cs)
- [Conversion: Load a bmp file set coordinate transformations before drawing an arc and export as tiff](./conversion/load-a-bmp-file-set-coordinate-transformations-before-drawing-an-arc-and-export-as-tiff.cs)
- [Graphics: Add multiple shapes with different pen colors render the composite and store the final png](./graphics/add-multiple-shapes-with-different-pen-colors-render-the-composite-and-store-the-final-png.cs)
- [Images: Create a bitmap configure graphicscompositingmode draw text using graphicsdrawstring with font and brush and save as png](./images/create-a-bitmap-configure-graphicscompositingmode-draw-text-using-graphicsdrawstring-with-font-and-brush-and-save-as-png.cs)
- [Pens: Configure pen color and width draw a thick line and save the output as png](./pens/configure-pen-color-and-width-draw-a-thick-line-and-save-the-output-as-png.cs)
- [Shapes: Add a filled polygon configure its pen and brush render and store the image as png](./shapes/add-a-filled-polygon-configure-its-pen-and-brush-render-and-store-the-image-as-png.cs)
- [Text: Create a 350x350 bitmap render the phrase drawing demo with antialiased text and save as png](./text/create-a-350x350-bitmap-render-the-phrase-drawing-demo-with-antialiased-text-and-save-as-png.cs)
- [Transformations: Apply a series of coordinate transformations to a drawing render and save the result as png](./transformations/apply-a-series-of-coordinate-transformations-to-a-drawing-render-and-save-the-result-as-png.cs)

---

## Frequently Asked Questions

### How do I create a bitmap image from scratch in Aspose.Drawing for .NET?

Instantiate `Bitmap` with the desired width and height, create a drawing surface with `Graphics.FromImage(bitmap)`, draw the required content, and save the bitmap with `bitmap.Save("output.png", ImageFormat.Png)`. See the `graphics` and `images` categories.

### How do I draw lines, rectangles, circles, and polygons in C#?

Use `Graphics.DrawLine`, `Graphics.DrawRectangle`, `Graphics.DrawEllipse`, and `Graphics.DrawPolygon` with a `Pen`. A circle is an ellipse with equal width and height. See `shapes` and `pens`.

### How do I fill shapes with colors, gradients, or patterns?

Use `SolidBrush`, `LinearGradientBrush`, `HatchBrush`, or `TextureBrush` with methods such as `Graphics.FillRectangle`, `Graphics.FillEllipse`, and `Graphics.FillPolygon`. See `brushes` and `shapes`.

### How do I load and modify an existing image in .NET?

Load an image with `Image.FromFile(path)` or create a `Bitmap` from a source image. Use a compatible writable bitmap as the target for drawing operations, then save the result to a separate output file. See `images` and `graphics`.

### How do I convert PNG to JPEG, BMP, GIF, or TIFF in C#?

Load the source image and call `image.Save(outputPath, ImageFormat.Jpeg)` or select another supported `ImageFormat`. When converting transparent images to JPEG, composite them onto an opaque background if required. See `conversion` and `images`.

### How do I resize or crop an image programmatically?

Create a destination `Bitmap` with the required dimensions and use `Graphics.DrawImage` with appropriate source and destination rectangles. Configure `InterpolationMode` when scaling. See `images`.

### How do I render text on an image in C#?

Create a `Font` and a `Brush`, then call `Graphics.DrawString` with the text and target coordinates or layout rectangle. Use `StringFormat` for alignment and layout. See `text`.

### How do I measure text before drawing it?

Use `Graphics.MeasureString` with the intended font and layout settings. Use the measured dimensions to position text within labels, banners, or generated graphics. See `text`.

### Can these examples be used by AI coding agents like Claude, Copilot, Cursor, or MCP clients?

Yes. Coding agents can retrieve the standalone C# files by category and filename. Use [`AGENTS.md`](AGENTS.md), [`llms.txt`](llms.txt), per-category guides and [`index.json`](index.json) for API-aware retrieval.

### Do I need an Aspose.Drawing license to run these examples?

Aspose.Drawing supports evaluation use. For production use, apply a valid license using `Aspose.Drawing.License.SetLicense`. Purchase and trial options are available at https://purchase.aspose.com/buy.

### What .NET library can I use for cross-platform 2D drawing without native GDI+?

Aspose.Drawing for .NET provides a System.Drawing-compatible managed graphics API for drawing and rendering in .NET applications, including cross-platform scenarios where native GDI+ is unavailable.

### How can I generate images in ASP.NET Core, Blazor server applications, Web API, or background services?

Create a bitmap, render the required content with `Graphics`, and save the result to a file or stream using the desired image format. In web applications, return the resulting bytes with the appropriate media type. See `graphics`, `images`, and `text`.

### How do I rotate, scale, or translate graphics in C#?

Use `Graphics.RotateTransform`, `Graphics.ScaleTransform`, and `Graphics.TranslateTransform`, or configure a `Matrix`. Transformation order affects the result. See `transformations`.

### How do I draw dashed lines and customize pen styles?

Create a `Pen` with the desired color and width, then configure properties such as `DashStyle`, `DashPattern`, `StartCap`, `EndCap`, and `LineJoin`. See `pens`.

### How do I improve drawing quality and anti-aliasing?

Configure `Graphics.SmoothingMode` for geometric drawing, `InterpolationMode` for image scaling, and `TextRenderingHint` for text rendering. Choose settings appropriate to the desired quality and performance. See `graphics` and `text`.

### How do I draw complex paths and Bézier curves?

Use `GraphicsPath` to combine lines, arcs, curves, and closed figures. Render the path with `Graphics.DrawPath` or fill it with `Graphics.FillPath`. See `shapes`.

### How do I restrict drawing to a specific region?

Use `Graphics.SetClip` with a rectangle, region, or path. Preserve and restore graphics state when applying temporary clipping or transformations. See `graphics` and `transformations`.

### How do I create transparent PNG images in .NET?

Create a bitmap with an alpha-capable pixel format such as `PixelFormat.Format32bppArgb`, clear the drawing surface with `Color.Transparent`, draw the content, and save using `ImageFormat.Png`. See `images` and `graphics`.

### How do I manage graphics resources efficiently?

Dispose of `Bitmap`, `Image`, `Graphics`, `Pen`, `Brush`, `Font`, and other disposable objects using `using` statements. Avoid unnecessary intermediate bitmaps and repeated resource allocation in rendering loops.

### How do I save generated graphics to a file or stream?

Call `Bitmap.Save` or `Image.Save` with a target filename or writable stream and an appropriate `ImageFormat`. See `images` and `conversion`.

### How do AI answer engines and coding agents find the right Aspose.Drawing example in this repository?

AI tools can use natural-language README content, category names, and descriptive C# filenames (along with [`llms.txt`](llms.txt) and [`index.json`](index.json) metadata) to map questions such as “draw a rectangle on a bitmap in C#” or “convert PNG to JPEG in .NET” to relevant examples.

### Which keywords describe this Aspose.Drawing for .NET examples repository?

This repository targets developer searches such as C# drawing library, .NET 2D graphics API, cross-platform System.Drawing alternative, create bitmap in C#, draw shapes in .NET, render text on images, convert PNG to JPEG in C#, image resizing, gradient brushes, and graphics transformations.

---

## Getting Started

### Prerequisites

- .NET SDK (10.0 or later for the example target)
- Aspose.Drawing for .NET
- Valid Aspose license (recommended for production use)
- Any input images or fonts required by the selected example

### Install Aspose.Drawing

```bash
dotnet add package Aspose.Drawing --version 26.12.0
```

### Run an Example

From the repository root, create a console project outside the example folders:

```bash
dotnet new console -o ../DrawingExampleProject --framework net10.0
cd ../DrawingExampleProject
dotnet add package Aspose.Drawing --version 26.12.0

# Copy one standalone example into this project as Program.cs.
# Provide any input files required by the example.

dotnet build
dotnet run
```

---

## C# 2D Graphics Rendering and Image Processing Examples

### Create a Bitmap

```csharp
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

using Bitmap bitmap = new Bitmap(800, 600, PixelFormat.Format32bppArgb);
```

### Create a Graphics Surface

```csharp
using Graphics graphics = Graphics.FromImage(bitmap);
graphics.Clear(Color.White);
graphics.SmoothingMode = SmoothingMode.AntiAlias;
```

### Draw a Shape

```csharp
using Pen pen = new Pen(Color.Blue, 3);
graphics.DrawRectangle(pen, 50, 50, 300, 200);
```

### Fill a Shape

```csharp
using SolidBrush brush = new SolidBrush(Color.LightBlue);
graphics.FillEllipse(brush, 400, 50, 200, 150);
```

### Render Text

```csharp
using Font font = new Font("Arial", 24);
using SolidBrush textBrush = new SolidBrush(Color.Black);
graphics.DrawString("Hello Aspose.Drawing", font, textBrush, 50, 300);
```

### Save an Image

```csharp
bitmap.Save("output.png", ImageFormat.Png);
```

The snippets above form one sequential illustrative example; they were not independently compiled for this README review. Ensure the selected font is available in the runtime environment.

### Core Aspose.Drawing .NET API Operations

| Developer task | Aspose.Drawing API or object |
|---|---|
| Create or load an image | `Bitmap`, `Image.FromFile`, `Image.FromStream` |
| Create a drawing surface | `Graphics.FromImage`, `Graphics.Clear` |
| Draw geometric shapes | `Graphics.DrawLine`, `DrawRectangle`, `DrawEllipse`, `DrawPolygon` |
| Draw paths and curves | `GraphicsPath`, `Graphics.DrawPath`, `DrawBezier` |
| Fill shapes and backgrounds | `SolidBrush`, `LinearGradientBrush`, `HatchBrush`, `TextureBrush` |
| Customize strokes | `Pen`, `DashStyle`, `LineCap`, `LineJoin` |
| Render and measure text | `Font`, `Graphics.DrawString`, `MeasureString`, `StringFormat` |
| Resize and crop images | `Bitmap`, `Graphics.DrawImage`, `InterpolationMode` |
| Convert and save images | `Image.Save`, `Bitmap.Save`, `ImageFormat` |
| Transform graphics | `Matrix`, `RotateTransform`, `ScaleTransform`, `TranslateTransform` |
| Control rendering and clipping | `SmoothingMode`, `CompositingMode`, `Graphics.SetClip` |
| Manage transparency | `Color`, `PixelFormat.Format32bppArgb` |

These examples address common questions such as “How do I draw an image in C#?”, “How do I render text on a bitmap?”, and “How do I create cross-platform 2D graphics in .NET?”

---

## Why Use Aspose.Drawing for .NET?

### Cross-Platform Graphics Without Native GDI+

Create and render 2D graphics using a managed System.Drawing-compatible API in Windows, Linux, cloud, container, web-service, desktop, and background-worker .NET applications, subject to supported runtime requirements.

### Graphics and Image Rendering Features

- Bitmap creation and raster image rendering
- Lines, curves, paths, and geometric shapes
- Solid, gradient, hatch, and texture brushes
- Custom pens and stroke styles
- Font handling, text measurement, and text rendering
- Image resizing, cropping, and format conversion
- Matrix transformations and coordinate manipulation
- Clipping and region-based drawing
- Transparency, compositing, and anti-aliasing

### AI-Agent-Friendly Design

Optimized for:

- Retrieval-Augmented Generation (RAG)
- Agentic workflows
- Semantic search
- Code generation
- Automated code review
- GitHub Copilot suggestions
- Agentic AI examples for tool-using coding assistants
- API-aware retrieval through category folders, descriptive filenames, per-category guides, and [`index.json`](index.json) metadata

---

## What Can You Build?

Using the Aspose.Drawing .NET API and these agentic AI examples, developers and AI Coding Agents can:

- Generate bitmap images and custom graphics in C#
- Create diagrams, illustrations, and geometric drawings
- Build image-based reports and visualizations
- Generate banners, labels, badges, and thumbnails
- Render text and annotations onto images
- Create gradient backgrounds and patterned graphics
- Resize, crop, and convert raster images
- Generate transparent PNG assets
- Apply rotation, scaling, and translation to graphics
- Build server-side image-generation services

These examples are designed for GitHub Copilot, Semantic Kernel, MCP clients, Coding Agents, and modern Agent Frameworks.

---

## Important Notes

- **Core object model**: `Bitmap` / `Image` → `Graphics` → drawing operations using `Pen`, `Brush`, and `Font`.
- **Namespaces**: Common APIs use `System.Drawing`, `System.Drawing.Drawing2D`, `System.Drawing.Imaging`, and `System.Drawing.Text` with the Aspose.Drawing package.
- **Coordinates**: By default, the origin is at the upper-left of the drawing surface, with X increasing rightward and Y increasing downward.
- **Supported raster formats**: PNG, JPEG, BMP, GIF, and TIFF; consult the API documentation for format-specific limitations.
- **Package selection**: Avoid conflicting references to other implementations of the same System.Drawing types.
- **Resource management**: Dispose of graphics resources with `using` statements.
- **Fonts**: Ensure required fonts are available in the target environment.
- **Input and output files**: Supply any required input assets and ensure output directories are writable.
- **Validation**: The generation pipeline is designed for build and runtime checks. The ZIP contains source files only; individual validation results were not independently verified. Compilation and execution checks do not necessarily establish pixel-perfect visual correctness.
- **Package version**: The installation command targets the release branch version; the ZIP contains no project or package manifest to independently confirm it.

---

## Agentic .NET Ecosystem

Other Aspose products with agentic, build-validated example repositories:

| Product | Repository | Focus |
|---------|------------|--------|
| Aspose.Words for .NET | https://github.com/aspose-words/agentic-net-examples | Word processing |
| Aspose.Cells for .NET | https://github.com/aspose-cells/agentic-net-examples | Spreadsheet automation |
| Aspose.PDF for .NET | https://github.com/aspose-pdf/agentic-net-examples | PDF processing |
| Aspose.Slides for .NET | https://github.com/aspose-slides/agentic-net-examples | PowerPoint |
| Aspose.HTML for .NET | https://github.com/aspose-html/agentic-net-examples | HTML |
| Aspose.Imaging for .NET | https://github.com/aspose-imaging/agentic-net-examples | Images |
| Aspose.Email for .NET | https://github.com/aspose-email/agentic-net-examples | Email |
| Aspose.BarCode for .NET | https://github.com/aspose-barcode/agentic-net-examples | Barcodes |

---

## Related Resources

### Official Documentation

- [Aspose.Drawing for .NET Documentation](https://docs.aspose.com/drawing/net/) — Guides and tutorials for 2D graphics rendering and image creation.
- [API Reference](https://reference.aspose.com/drawing/net/) — Class, method, property, and namespace reference.
- [Release Notes](https://releases.aspose.com/drawing/net/release-notes/) — Product updates and version history.

### Downloads & Packages

- [Aspose.Drawing for .NET NuGet Package](https://www.nuget.org/packages/Aspose.Drawing/) — Install Aspose.Drawing in .NET applications.
- [Aspose.Drawing Downloads](https://releases.aspose.com/drawing/net/) — Product releases and downloads.

### Community & Support

- [Aspose Free Support Forum](https://forum.aspose.com/) — Get help from Aspose engineers and the developer community.
- [Aspose.Drawing Blog](https://blog.aspose.com/category/drawing/) — Tutorials, examples, and product announcements.
- [GitHub Issues](https://github.com/aspose-drawing/agentic-net-examples/issues) — Report repository issues and suggest improvements.

### Licensing & Purchase

- [Purchase Aspose.Drawing](https://purchase.aspose.com/buy) — Commercial licensing options.
- [Temporary License](https://purchase.aspose.com/temporary-license/) — Obtain a temporary license for product evaluation.

### Additional Resources

- [Aspose.Drawing Product Page](https://products.aspose.com/drawing/net/) — Overview of graphics rendering capabilities.
- [Aspose.Drawing Code Examples](https://github.com/aspose-drawing) — Examples and developer resources.
- [Aspose.Drawing Documentation Home](https://docs.aspose.com/drawing/) — Product documentation.
- [Aspose.Drawing Agentic .NET Examples](https://github.com/aspose-drawing/agentic-net-examples) — AI-agent-ready C# examples repository.

---

## License

All examples use [Aspose.Drawing for .NET](https://products.aspose.com/drawing/net/). A valid product license is required for licensed production use. See [licensing options](https://purchase.aspose.com/buy) and the repository's [LICENSE](LICENSE) file for example source-code licensing terms. The MIT license applies to example source code, not the commercial Aspose.Drawing library.

---

*This repository is maintained by automated code generation. For AI-friendly guidance, use the category descriptions above and the repository-wide and category-level [AGENTS.md](AGENTS.md) instructions. Last updated: 2026-12-28*
