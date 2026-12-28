using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current working directory (no absolute paths)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source bitmap that we will later load.
        // -----------------------------------------------------------------
        using (var sourceBitmap = new Bitmap(200, 200))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background
                g.Clear(Color.White);

                // Draw a light‑gray ellipse as placeholder content
                using (var ellipsePen = new Pen(Color.LightGray, 5))
                {
                    g.DrawEllipse(ellipsePen, 20, 20, 160, 160);
                }
            }

            // Save the bitmap so it can be loaded later.
            sourceBitmap.Save(inputPath);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the bitmap, apply transforms, draw a shape, and save.
        // -----------------------------------------------------------------
        using (var bitmap = new Bitmap(inputPath))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Move the origin to the centre of the image.
                graphics.TranslateTransform(bitmap.Width / 2f, bitmap.Height / 2f);

                // Rotate 45 degrees around the new origin.
                graphics.RotateTransform(45f);

                // Move the origin back to the top‑left corner.
                graphics.TranslateTransform(-bitmap.Width / 2f, -bitmap.Height / 2f);

                // Draw a red rectangle after the transforms have been applied.
                using (var rectPen = new Pen(Color.Red, 3))
                {
                    graphics.DrawRectangle(rectPen, 50, 50, 100, 100);
                }
            }

            // Save the transformed image as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Transformed image saved to: {outputPath}");
    }
}
