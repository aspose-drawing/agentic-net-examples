using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "scaled_gradient.png");

        try
        {
            // Create a bitmap of 400x300 pixels with 32bpp ARGB format
            using (var bitmap = new Bitmap(400, 300, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Apply a scaling transformation (1.5x in both directions)
                    graphics.ScaleTransform(1.5f, 1.5f);

                    // Define a rectangle that will be filled (coordinates are before scaling)
                    var rect = new Rectangle(50, 50, 200, 150);

                    // Create a linear gradient brush from blue to orange, left‑to‑right
                    using (var gradientBrush = new LinearGradientBrush(
                        rect,
                        Color.Blue,
                        Color.Orange,
                        LinearGradientMode.Horizontal))
                    {
                        // Fill the rectangle with the gradient
                        graphics.FillRectangle(gradientBrush, rect);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them silently
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
