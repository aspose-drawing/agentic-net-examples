using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Prepare temporary working directory
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workDir);

        string gifPath = Path.Combine(workDir, "sample.gif");
        string tiffPath = Path.Combine(workDir, "result.tiff");

        // 1. Create a simple GIF image programmatically
        CreateSampleGif(gifPath);

        // 2. Load the GIF, draw an arc, fill an ellipse, and save as TIFF
        ProcessImage(gifPath, tiffPath);

        Console.WriteLine($"Processing completed. TIFF saved to: {tiffPath}");
    }

    private static void CreateSampleGif(string path)
    {
        // Create a 200x200 bitmap with a white background (32‑bpp ARGB to avoid indexed format)
        using (var bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.White);

            // Draw a simple red rectangle for visual reference
            using (var pen = new Pen(Color.Red, 1))
            {
                graphics.DrawRectangle(pen, 20, 20, 160, 160);
            }

            // Save as GIF
            bitmap.Save(path, ImageFormat.Gif);
        }
    }

    private static void ProcessImage(string inputPath, string outputPath)
    {
        // Load the source GIF (may be indexed) into a temporary bitmap
        using (var source = new Bitmap(inputPath))
        {
            // Create a mutable 32‑bpp bitmap with the same size
            using (var bitmap = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Copy original image onto the mutable bitmap
                graphics.DrawImage(source, 0, 0, source.Width, source.Height);

                // Draw an arc (blue, 3px wide) covering half an ellipse
                using (var penArc = new Pen(Color.Blue, 3))
                {
                    RectangleF arcRect = new RectangleF(50, 50, 100, 100);
                    graphics.DrawArc(penArc, arcRect, 0, 180);
                }

                // Fill an ellipse with a semi‑transparent green brush
                using (var brush = new SolidBrush(Color.FromArgb(128, Color.Green)))
                {
                    RectangleF ellipseRect = new RectangleF(70, 70, 60, 60);
                    graphics.FillEllipse(brush, ellipseRect);
                }

                // Save the modified image as TIFF
                bitmap.Save(outputPath, ImageFormat.Tiff);
            }
        }
    }
}
