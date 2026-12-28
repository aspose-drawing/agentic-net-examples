using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file paths.
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.png");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source image and save it locally.
        // -----------------------------------------------------------------
        using (var sourceBitmap = new Bitmap(300, 300))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background.
                g.Clear(Color.LightGray);

                // Draw a border rectangle.
                using (var borderPen = new Pen(Color.DarkGray, 2))
                {
                    g.DrawRectangle(borderPen, 0, 0, sourceBitmap.Width - 1, sourceBitmap.Height - 1);
                }
            }

            // Save the source image as PNG.
            sourceBitmap.Save(sourcePath, ImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the image, translate the origin, draw an arc, and save.
        // -----------------------------------------------------------------
        using (var bitmap = new Bitmap(sourcePath))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Shift drawing origin.
                graphics.TranslateTransform(50f, 50f);

                // Draw a red arc.
                using (var pen = new Pen(Color.Red, 3))
                {
                    Rectangle arcBounds = new Rectangle(0, 0, 200, 200);
                    graphics.DrawArc(pen, arcBounds, 0f, 270f);
                }
            }

            // Save the modified image as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Arc drawing complete. Output saved to: {outputPath}");
    }
}
