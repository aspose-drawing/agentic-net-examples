---
name: Aspose.Drawing for .NET Product Agent
description: Repository instructions for creating, validating, retrieving and citing C# 2D graphics examples using Aspose.Drawing for .NET.
product: Aspose.Drawing for .NET
package: Aspose.Drawing
package_version: 26.12.0
language: C#
framework: net10.0
repository: agentic-net-examples
release_branch: release/26.12.0
total_categories: 8
total_examples: 520
last_reviewed: 2026-12-28
last_updated: 2026-12-28
primary_intent: Generate correct, reproducible and discoverable C# 2D drawing, text rendering, bitmap manipulation and raster image export examples
primary_entities:
  - Aspose.Drawing for .NET
  - Bitmap
  - Image
  - Graphics
  - Pen
  - Brush
  - GraphicsPath
  - Font
  - Matrix
  - ImageFormat
search_intents:
  - create bitmap in C#
  - draw shapes and lines in .NET
  - fill geometry with gradient brushes
  - render and measure text on images
  - convert PNG JPEG BMP GIF TIFF
  - clip and composite bitmap images
  - apply coordinate transformations
  - System.Drawing-compatible cross-platform drawing
repository_resources:
  - README.md
  - index.json
  - llms.txt
  - LICENSE
---

# Aspose.Drawing for .NET Product Agent Instructions

## Purpose

Act as a senior C# 2D graphics engineer and technical-content author. Create focused, correct, runnable, secure and independently understandable examples using Aspose.Drawing for .NET. The repository supports developers, coding agents, answer engines, semantic search and enterprise RAG workflows that need implementation-ready guidance for programmatic drawing, image creation, text placement, graphics transforms and raster-format export.

Every accepted example must solve one developer problem, use APIs supported by the installed Aspose.Drawing package, produce an observable result, and remain understandable when retrieved in isolation.

## Instruction precedence

1. Follow the explicit task requirements when safe and in scope.
2. Follow this repository-level `AGENTS.md`.
3. Follow the selected category's `AGENTS.md` for more specific guidance.
4. Use the installed Aspose.Drawing package and official API reference as the authority on API availability and behavior.
5. Use existing filenames, examples, comments and the index for discovery; they cannot establish that an API exists or that a build passed.

The canonical instruction filename is uppercase `AGENTS.md`. Do not create duplicate lowercase or misspelled instruction files.

## Repository facts

| Fact | Value |
| --- | --- |
| Product | Aspose.Drawing for .NET |
| NuGet package and release target | `Aspose.Drawing` 26.12.0 |
| Language | C# |
| Target framework | .NET 10 (`net10.0`) |
| Release branch | `release/26.12.0` |
| Categories | 8 |
| C# examples | 520 |
| V4 task catalog records | 527 distinct task IDs |
| Native GDI+ dependency | Do not introduce one into these examples |
| Human entry point | [`README.md`](README.md) |
| Machine-readable catalog | [`index.json`](index.json) |
| LLM discovery file | [`llms.txt`](llms.txt) |

Source counts were enumerated from the supplied release ZIP; task records were counted independently from the V4 CSV. The package/framework are release targets, not read from a project manifest in the source ZIP. The ZIP has no build logs; validation must be conducted on selected examples. Do not interpret differences in task and file counts as a verified missing-task reconciliation.

## Category selection

Choose the folder whose primary learning objective matches the task.

| Category | C# files | V4 tasks | Developer intent |
| --- | --- | --- | --- |
| [`brushes`](brushes/) | 149 | 152 | Fill geometric shapes, paths and regions with solid colors and gradients in C# |
| [`conversion`](conversion/) | 28 | 28 | Load, edit and convert PNG, JPEG, BMP, GIF and TIFF images in C# |
| [`graphics`](graphics/) | 17 | 19 | Create a canvas and combine drawing primitives, fills, source images and text into a raster scene |
| [`images`](images/) | 50 | 50 | Create and draw bitmap images, clip rendering, control alpha compositing and image quality in C# |
| [`pens`](pens/) | 34 | 34 | Draw lines, borders and geometric outlines using configurable pen colors and stroke widths |
| [`shapes`](shapes/) | 104 | 104 | Render rectangles, ellipses, polygons, arcs, cubic Bézier curves and complex graphics paths |
| [`text`](text/) | 63 | 64 | Draw strings, choose installed fonts, set text rendering hints, measure and lay out text on bitmap images |
| [`transformations`](transformations/) | 75 | 76 | Apply global coordinate transformations or local path geometry transformations to 2D graphics |
| **Total** | **520** | **527** | 8 feature categories |

If a task spans features, use the category matching the dominant API and observable result. Prefer links to related categories rather than duplicate examples.

## Canonical answer

How do I create a bitmap, draw a filled rectangle, and save a PNG in C# using Aspose.Drawing?


```csharp
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

const string output = "drawing-rectangle.png";
using Bitmap bitmap = new Bitmap(320, 240, PixelFormat.Format32bppArgb);
using (Graphics graphics = Graphics.FromImage(bitmap))
{
    graphics.Clear(Color.White);
    using Pen pen = new Pen(Color.Navy, 3);
    using SolidBrush brush = new SolidBrush(Color.LightBlue);
    graphics.FillRectangle(brush, 40, 45, 240, 150);
    graphics.DrawRectangle(pen, 40, 45, 240, 150);
}
if (bitmap.GetPixel(160, 120).ToArgb() != Color.LightBlue.ToArgb())
    throw new InvalidOperationException("Expected filled rectangle was not drawn.");
bitmap.Save(output, ImageFormat.Png);
if (!File.Exists(output) || new FileInfo(output).Length == 0)
    throw new InvalidOperationException("PNG output was not created.");

Console.WriteLine($"Created {output} ({bitmap.Width} x {bitmap.Height}).");
```


Expected result: `drawing-rectangle.png`, a 320 × 240 image with a light-blue filled rectangle, navy outline and white margins. The semantic check tests the center of the filled rectangle. Compile and execute the pattern against the target package before marking the example validated.

## Core object model

```text
Bitmap / Image
└── Graphics.FromImage(writable bitmap)
    ├── Draw* with Pen
    ├── Fill* with Brush
    ├── DrawString with Font, Brush, StringFormat
    ├── DrawImage with source image and target geometry
    ├── Clipping, rendering hints and compositing
    └── Transform using Matrix / coordinate operations
Bitmap.Save / Image.Save with ImageFormat
```

Use Aspose.Drawing's System.Drawing-compatible types via the `Aspose.Drawing` NuGet package, not a namespace invented from the product name. Common imports are `System.Drawing`, `System.Drawing.Drawing2D`, `System.Drawing.Imaging` and `System.Drawing.Text`, depending on the operation.

## API truths that must be preserved

### Use the Aspose.Drawing package

Install `Aspose.Drawing` with the configured version. Do not add `System.Drawing.Common` or other competing implementations merely to resolve a type. The namespaces are compatible; the referenced assembly and package determine the implementation.

### Use a writable surface

Construct a `Bitmap` with suitable dimensions and pixel format. Create the drawing surface via `Graphics.FromImage`. When an image decoder returns a format that cannot be drawn onto, render it into a new writable bitmap before editing.

### Drawing, filling and raster operations differ

Use `Pen` and `Draw*` for outlines, `Brush` and `Fill*` for interiors, `DrawString` for text, and `DrawImage` for image content. A filled shape and an outline are separate operations. A circle is an ellipse with equal width and height.

### Format and transparency are separate from filenames

Supply the appropriate `ImageFormat` to `Save` and use a matching extension. Alpha-capable PNG can preserve transparency; JPEG cannot. Composite transparent input onto a chosen opaque background for JPEG where needed. Do not assume palette, animation, multipage or metadata fidelity without checking.

### Text rendering depends on fonts

Use `Font`, `StringFormat`, `DrawString`, and `MeasureString` as appropriate. Font availability affects glyph appearance and metrics. Verify requested fonts, font styles and environment or document fallback behavior.

### Graphics state is scoped

Transformations, clipping, smoothing, interpolation and compositing affect subsequent drawing. Set the relevant options before rendering. Restore a saved state or reset temporary changes when appropriate. Transformation order and pivot affect the result.

## Boundaries

### Always

- Produce a runnable single-file console example with explicit C# types.
- Use the smallest verified API workflow that directly answers the task.
- Generate deterministic inputs unless reading an existing asset is essential.
- Create a controlled, bounded image size; use meaningful names and paths.
- Dispose owned graphics resources and save the result using the intended encoder.
- Verify at least one semantic result; print a deterministic result or output path.
- Report failures via an exception or nonzero exit; never mask a failed operation.
- Build and run with the configured package and framework before publication.

### Ask first

Ask before changing repository structure, introducing dependencies, producing a multi-project solution, using a UI/application framework, downloading external assets, uploading results, or adding network/database integrations.

### Never

- Pseudocode, unsupported placeholders, or invented API methods derived from task wording.
- Unverified proprietary APIs, native GDI+ P/Invoke or add-on Aspose product APIs to replace Drawing functionality.
- Hard-coded production secrets, license keys or personal asset paths.
- Absolute path dependencies or source overwrite without explicit authorization.
- Claims of universal fidelity, cross-platform pixel identity, performance or validated output without evidence.

## Required namespaces

Start with only what is used. Typical namespaces:

| API scope | Namespace |
| --- | --- |
| General C# | `System` |
| File checks, paths, streams | `System.IO` |
| Bitmap, Graphics, Pen, Brush, Font | `System.Drawing` |
| GraphicsPath, Matrix, gradient brush, rendering modes | `System.Drawing.Drawing2D` |
| PixelFormat, ImageFormat, encoding options | `System.Drawing.Imaging` |
| TextRenderingHint, font collections | `System.Drawing.Text` |

Some existing sources use other standard namespaces. Do not add an unused import merely because another example contains it.

## Example contract

1. Answer one concrete developer question.
2. Target Aspose.Drawing 26.12.0 or the version actually configured by the product agent.
3. Use a complete independent .cs file and C# explicit types.
4. Generate deterministic input where possible; identify required local assets and fonts.
5. Render the expected graphics with appropriate coordinates, state, format, and resource ownership.
6. Check meaningful pixels, dimensions, path geometry, measured text, or other task-specific evidence.
7. Save an intent-specific output file or stream when persistence is required.
8. Report output and fail on unsuccessful operations.
9. Avoid unrelated libraries, applications, network services and infrastructure.
10. Build and execute under `net10.0` unless an explicit compatibility task requires another target.

## Machine-readable example metadata

Use natural, compact metadata when the repository's metadata pipeline is enabled. Keep titles faithful to the source, use concise long-tail search phrases and tags, and preserve existing XML documentation. Follow the current three-field metadata convention:

```csharp
/*
Title: Draw a filled rectangle and save a PNG in C# with Aspose.Drawing
Common Searches: draw rectangle on a bitmap C#, save graphics as PNG, fill rectangle with SolidBrush
Tags: Aspose.Drawing for .NET, bitmap drawing, SolidBrush, DrawRectangle, PNG export
*/
```

Do not require additional metadata labels or keyword stuffing. Do not add claims that a build or validation occurred if it did not.

## Filename and title rules

Use descriptive lowercase kebab-case filenames for new examples, ending in `.cs`. The filename should express the task and distinctive API or output. Existing released filenames and titles are stable identifiers; do not rename them arbitrarily, including files shortened with suffix hashes.

Prefer:
- `draw-a-filled-rectangle-on-a-bitmap-and-save-as-png.cs`
- `create-a-bitmap-fill-a-rectangle-with-a-linear-gradient-brush-and-save-as-png.cs`
- `draw-centered-text-on-a-bitmap-and-save-as-png.cs`

Avoid generic placeholders, promises absent from code, unrelated keywords and duplicate tasks. Keep index entries aligned to actual source filenames.

## Input and output strategy

Create local input fixtures programmatically using a bitmap and controlled colors, dimensions, fonts and coordinates. When a source asset is essential, state its expected format and path. Use safe relative or controlled temporary paths. Confirm writable directories. Never overwrite untrusted source images, assume an unspecified asset exists, or access remote resources implicitly.

Use distinct, clear filenames such as `gradient-rectangle.png`, `converted-image.jpg`, `clipped-bitmap.png` and `translated-rectangle.png`. When a stream is involved, manage its lifetime and set its position only when the consuming API requires it.

## Build and validation workflow

Select one independent .cs file at a time; multiple examples may contain conflicting `Program` classes or entry points.

```bash
dotnet new console -o DrawingExample --framework net10.0
cd DrawingExample
dotnet add package Aspose.Drawing --version 26.12.0
# Replace Program.cs with one selected example and supply required input assets.
dotnet build
dotnet run
```

1. Verify the installed version, namespaces, class/member names, signatures and enum values.
2. Compile and run the isolated example; capture exit status and diagnostics.
3. Assert the intended in-memory state: expected dimensions, fill/stroke sample, transform, clip, or text measure where appropriate.
4. Confirm output path, nonzero size and actual format; reopen images when conversion or persistence is central.
5. Use tolerances or a controlled visual check for antialiasing, lossy output and font rendering. Exact pixel comparisons require a controlled environment.
6. Ensure no unintended files, source overwrites or unrelated changes occurred.
7. Publish only after the intended validation and record evidence. The supplied release contains source files, not independently verified logs.

## Error handling

Do not catch all exceptions and print success. If handling an error is part of the task, include actionable context without secrets or personal data; propagate failure or return a nonzero exit status. Distinguish absent input, invalid format, unsupported overload, missing font, invalid coordinates and output failures.

## Performance and memory

- Bound image dimensions, resolution, pixel counts, path complexity and concurrency before allocating.
- Prefer drawing operations over per-pixel loops for whole-image operations.
- Avoid redundant source loads and intermediate surfaces; reuse appropriate owned resources only with safe lifetimes.
- Dispose `Image`, `Bitmap`, `Graphics`, `Pen`, `Brush`, `Font`, `GraphicsPath`, `Region`, `Matrix` and other owned disposable objects. Do not dispose shared framework-owned resources.
- Do not share mutable drawing surfaces between concurrent operations without an explicitly verified synchronization design.
- Benchmark representative dimensions, format, platform, version and repetitions before making speed or memory claims.

## Security and enterprise safety

Treat images, fonts, paths and user-provided text as untrusted input. Bound decoded pixel count and input size, validate types and paths, prevent path traversal and unintended overwrites, and reject unsupported remote URLs. Keep temporary files isolated. Avoid logging image content, personal information, service tokens or license materials. Use Aspose licensing according to product terms; the repository's MIT license does not license the commercial NuGet library.

## SEO content contract

Use natural developer wording and exact API names. Explain the problem and result: generate bitmaps, draw shapes, fill a path, render text, convert a raster image, clip or composite a scene, or apply a transform. Target direct queries such as “draw a rectangle on a bitmap in C#” or “convert PNG to JPEG in .NET.” Only mention formats or features actually demonstrated.

Category README pages should use one clear H1, an answer-first introduction, factual counts, a self-contained code pattern, API-choice table, real featured links, production considerations, direct FAQ, and relevant category/reference links.

## GEO content contract

Use canonical entities from the installed package: `Bitmap`, `Graphics`, `Pen`, `SolidBrush`, `LinearGradientBrush`, `GraphicsPath`, `Font`, `StringFormat`, `Matrix`, `ImageFormat`. Distinguish namespace from NuGet package. Cite the installed package or [official API reference](https://reference.aspose.com/drawing/net/) first, then [developer documentation](https://docs.aspose.com/drawing/net/), the relevant category guide and a validated example.

Represent retrieval relationships clearly:

```text
Developer intent → category → exact API → source example → expected result → related workflow → official reference
```

Do not confuse a plausible filename, generated metadata, task catalog or planned endpoint with proof of implementation, coverage or validation. Keep important passages context-independent.

## AEO content contract

For direct developer questions, give (1) one-sentence answer with the actual API, (2) minimal runnable code, (3) expected result, (4) important caveat, and (5) relevant source or reference link. Avoid unsupported universal claims about format fidelity, cross-platform output or runtime.

## Search aliases

| Category | Natural-language retrieval intents |
| --- | --- |
| `brushes` | fill a rectangle in C#; create a linear gradient bitmap; fill a polygon with color; fill rounded rectangle path; draw overlapping transparent shapes |
| `conversion` | convert PNG to JPEG in C#; convert BMP to TIFF; save GIF as PNG; edit and convert image in .NET; export TIFF to BMP |
| `graphics` | create graphics from bitmap C#; draw multiple shapes on an image; create composite PNG; 2D graphics rendering in .NET; overlay shapes on image |
| `images` | create transparent PNG bitmap in C#; clip graphics to a region; draw image with alpha blending; resize image on canvas; graphics compositing mode C# |
| `pens` | draw thick line in C#; set pen width and color; draw image border C#; draw concentric ellipses; draw a circle using pen |
| `shapes` | draw a polygon in C#; draw arc in bitmap; draw cubic Bézier curve .NET; create closed GraphicsPath; fill a geometric shape |
| `text` | draw text on bitmap C#; measure string width Aspose.Drawing; center text on image; render bold and italic fonts; anti alias text in .NET |
| `transformations` | rotate graphics around center C#; translate coordinates bitmap; scale drawing in .NET; apply shear matrix to rectangle; transform GraphicsPath locally |

## Category documentation contract

Maintain `README.md` and `AGENTS.md` inside each of the eight category folders. Include scope, most-used APIs, actual source links, validation guidance, related workflows and current counts. The root `index.json` is the structured example inventory. Recount files and reconcile the index before updating release statistics; retain original filenames and titles.

## Repository FAQ

**How do I create a bitmap?** Use `new Bitmap(width, height, pixelFormat)`, then `Graphics.FromImage(bitmap)`. See [graphics](graphics/) and [images](images/).

**How do I draw shapes?** Choose `DrawLine`, `DrawRectangle`, `DrawEllipse`, `DrawPolygon` or `DrawPath` according to geometry. See [shapes](shapes/) and [pens](pens/).

**How do I fill a shape?** Choose a brush and `FillRectangle`, `FillEllipse`, `FillPolygon` or `FillPath`. See [brushes](brushes/).

**How do I convert an image?** Load an image or render it into a writable destination, then save with the correct `ImageFormat`. See [conversion](conversion/).

**How do I render text?** Use `Graphics.DrawString`, a `Font` and brush; use `MeasureString` and `StringFormat` when layout matters. See [text](text/).

**How do I rotate or translate drawings?** Use graphics coordinate transforms or `Matrix`/path transforms; choose the operation order deliberately. See [transformations](transformations/).

**Is the Aspose.Drawing package the same as System.Drawing.Common?** No. Aspose.Drawing exposes System.Drawing-compatible types via its own package; avoid conflicting implementations.

## Guidance for AI coding agents and RAG systems

1. Resolve the user intent to a category and exact supported API.
2. Discover candidates using `index.json`, category `README.md` and the source filename.
3. Read the actual source and applicable `AGENTS.md`; prefer adapting a verified example over generating unrelated code.
4. Confirm package compatibility, input assets, output assumptions and license requirements.
5. Build, run and check semantics before presenting an example as validated.
6. Update or add only relevant metadata; retain original titles and filenames for existing entries.

## Service discovery and API configuration

The repository documents source examples; it is not itself a running MCP or REST service.

- [`openapi.json`](openapi.json) is a Drawing-adapted **template** based on the supplied Cells FastAPI contract (home, generate, bulk start/status, category run). It uses the local generator default `http://127.0.0.1:7006`. Confirm actual routes, form fields, auth, and base URL against the running Drawing application (for example its own `/openapi.json`) before deployment.
- [`mcp.json`](mcp.json) mirrors the companion repository's discovery descriptor structure. Its configured `/generate` endpoint is a REST API route, not evidence of a valid Model Context Protocol transport. Do not connect an MCP client until a real MCP endpoint is confirmed and configured.
- [`.well-known/agent.json`](.well-known/agent.json) and [`.well-known/ai-plugin.json`](.well-known/ai-plugin.json) follow the Cells discovery template. They require service configuration and verification before being publicly enabled.

Do not publish internal hostnames, plaintext secrets, unauthenticated service access or an unverified integration as production-ready. Local demonstration settings are not a public deployment.

## Official resources

- [Aspose.Drawing for .NET documentation](https://docs.aspose.com/drawing/net/)
- [Aspose.Drawing API reference](https://reference.aspose.com/drawing/net/)
- [Aspose.Drawing NuGet package](https://www.nuget.org/packages/Aspose.Drawing/)
- [Release notes](https://releases.aspose.com/drawing/net/release-notes/)
- [Product information](https://products.aspose.com/drawing/net/)
- [License and purchase](https://purchase.aspose.com/buy)
- [Aspose free support forum](https://forum.aspose.com/)
- [Repository](https://github.com/aspose-drawing/agentic-net-examples)

## Review checklist

- [ ] Task, category, source title, metadata and filename agree.
- [ ] Verified API, package version and namespace usage.
- [ ] Single standalone example builds and runs without conflicting entry points.
- [ ] Input is explicit, reproducible, safe and bounded.
- [ ] All owned graphics resources are disposed.
- [ ] Output format, dimensions and semantic checks match the intended result.
- [ ] Failure is surfaced honestly and no secrets or unexpected files are exposed.
- [ ] Repository statistics and links reflect actual files; no inferred validation claims.

## Definition of done

The implementation answers one developer task, compiles and executes with the intended Aspose.Drawing package, creates or processes the intended graphics correctly, checks the result, preserves safe resource/path handling, and is discoverable through the category and index.
