using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const int rings = 6;                     // number of concentric rings
        const int margin = 10;                    // margin around the outermost circle
        int maxRadius = Math.Min(width, height) / 2 - margin;
        int ringWidth = maxRadius / rings;

        string outputPath = Path.Combine(Environment.CurrentDirectory, "concentric_circles.png");

        try
        {
            // Create a bitmap with 32‑bit ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            // Obtain a graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                float centerX = width / 2f;
                float centerY = height / 2f;

                // Draw each ring, alternating fill colors
                for (int i = 0; i < rings; i++)
                {
                    int radius = maxRadius - i * ringWidth;
                    var rect = new RectangleF(
                        centerX - radius,
                        centerY - radius,
                        radius * 2,
                        radius * 2);

                    // Choose fill color based on ring index
                    Color fillColor = (i % 2 == 0) ? Color.LightBlue : Color.LightGray;

                    using (var brush = new SolidBrush(fillColor))
                    {
                        graphics.FillEllipse(brush, rect);
                    }

                    // Optional: draw a thin black outline for each ring
                    using (var pen = new Pen(Color.Black, 1))
                    {
                        graphics.DrawEllipse(pen, rect);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
                }
                else
                {
                    Console.Error.WriteLine($"Image file exists but is empty: {outputPath}");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create image file: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors; do not swallow them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
