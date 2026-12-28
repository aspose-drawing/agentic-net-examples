using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file name (relative to the current working directory)
        const string outputFileName = "alpha_blend.png";

        // Ensure any previous file is removed to avoid confusion
        if (File.Exists(outputFileName))
        {
            File.Delete(outputFileName);
        }

        // Create a bitmap with a known size and a solid background
        using (var bitmap = new Bitmap(400, 300))
        {
            // Obtain a Graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering (optional but improves visual result)
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.CompositingMode = CompositingMode.SourceOver; // Enable alpha blending
                graphics.CompositingQuality = CompositingQuality.HighQuality;

                // Fill the entire bitmap with a light gray background
                using (var backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                }

                // First semi‑transparent shape: a red rectangle (50% opacity)
                using (var redBrush = new SolidBrush(Color.FromArgb(128, 255, 0, 0))) // 128/255 ≈ 50%
                {
                    graphics.FillRectangle(redBrush, 50, 50, 200, 150);
                }

                // Second semi‑transparent shape: a blue ellipse overlapping the rectangle (30% opacity)
                using (var blueBrush = new SolidBrush(Color.FromArgb(77, 0, 0, 255))) // 77/255 ≈ 30%
                {
                    graphics.FillEllipse(blueBrush, 150, 100, 200, 150);
                }

                // Optional: draw outlines with fully opaque pens to illustrate boundaries
                using (var blackPen = new Pen(Color.Black, 2))
                {
                    graphics.DrawRectangle(blackPen, 50, 50, 200, 150);
                    graphics.DrawEllipse(blackPen, 150, 100, 200, 150);
                }
            }

            // Save the bitmap as PNG (supports alpha channel)
            bitmap.Save(outputFileName, ImageFormat.Png);
        }

        // Verify that the file was created and report a sample pixel value
        if (!File.Exists(outputFileName))
        {
            Console.Error.WriteLine($"Failed to create the output file '{outputFileName}'.");
            Environment.Exit(1);
        }

        // Load the saved image to read a pixel from the overlapping region
        using (var resultImage = new Bitmap(outputFileName))
        {
            // Choose a point that lies inside both shapes (e.g., (200,150))
            Color sampleColor = resultImage.GetPixel(200, 150);
            Console.WriteLine($"Sample pixel at (200,150): A={sampleColor.A}, R={sampleColor.R}, G={sampleColor.G}, B={sampleColor.B}");
        }

        Console.WriteLine($"Image successfully saved to '{Path.GetFullPath(outputFileName)}'.");
    }
}
