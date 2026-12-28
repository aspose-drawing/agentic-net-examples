using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        // Create a 400x400 bitmap with 32‑bit ARGB pixel format
        using (var bitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
        {
            // Obtain a Graphics object for drawing
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                // Ensure high‑quality rendering
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.CompositingMode = CompositingMode.SourceOver; // Explicitly set SourceOver
                g.CompositingQuality = CompositingQuality.HighQuality;

                // Clear background with white (fully opaque)
                g.Clear(Color.White);

                // Create semi‑transparent pens
                using (Pen penRed = new Pen(Color.FromArgb(128, 255, 0, 0), 8))   // 50% transparent red
                using (Pen penGreen = new Pen(Color.FromArgb(128, 0, 255, 0), 8)) // 50% transparent green
                using (Pen penBlue = new Pen(Color.FromArgb(128, 0, 0, 255), 8))  // 50% transparent blue
                {
                    // Draw overlapping shapes
                    // Red rectangle
                    g.DrawRectangle(penRed, new Rectangle(50, 50, 300, 200));

                    // Green ellipse overlapping the rectangle
                    g.DrawEllipse(penGreen, new Rectangle(150, 100, 200, 200));

                    // Blue diagonal line crossing both shapes
                    g.DrawLine(penBlue, new Point(0, 0), new Point(400, 400));
                }

                // OPTIONAL: Demonstrate drawing an image onto the bitmap using SourceOver
                // Create a small temporary bitmap (a solid magenta square)
                using (var tempBmp = new Bitmap(100, 100, PixelFormat.Format32bppArgb))
                {
                    using (Graphics tg = Graphics.FromImage(tempBmp))
                    {
                        tg.Clear(Color.FromArgb(200, 255, 0, 255)); // Semi‑transparent magenta
                    }

                    // Draw the temporary bitmap onto the main bitmap at (150,150)
                    g.DrawImage(tempBmp, new Rectangle(150, 150, 100, 100));
                }
            }

            // Save the result as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image saved successfully to: {outputPath}");
    }
}
