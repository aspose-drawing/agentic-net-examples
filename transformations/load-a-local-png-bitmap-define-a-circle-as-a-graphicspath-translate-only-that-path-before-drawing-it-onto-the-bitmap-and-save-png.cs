using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare file paths (relative to the current directory)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source PNG image programmatically.
        // -----------------------------------------------------------------
        const int srcWidth = 200;
        const int srcHeight = 200;

        using (var sourceBitmap = new Bitmap(srcWidth, srcHeight))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background with a light colour
                g.Clear(Color.LightGray);
            }

            // Save the source image as PNG
            sourceBitmap.Save(inputPath, ImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the PNG, create a circle path, translate it, draw it.
        // -----------------------------------------------------------------
        using (var bitmap = new Bitmap(inputPath))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Create a GraphicsPath that contains a circle (ellipse with equal width/height)
                using (var circlePath = new GraphicsPath())
                {
                    // Circle of radius 25 positioned at (0,0) – will be moved later
                    const int radius = 25;
                    circlePath.AddEllipse(0, 0, radius * 2, radius * 2);

                    // Translate only the path (not the whole graphics surface)
                    using (var translateMatrix = new Matrix())
                    {
                        // Move the circle to (80,60) within the bitmap
                        translateMatrix.Translate(80f, 60f);
                        circlePath.Transform(translateMatrix);
                    }

                    // Draw the translated circle onto the bitmap
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawPath(pen, circlePath);
                    }
                }
            }

            // Save the modified bitmap as a new PNG file
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Input image created at: {inputPath}");
        Console.WriteLine($"Output image with translated circle saved at: {outputPath}");
    }
}
