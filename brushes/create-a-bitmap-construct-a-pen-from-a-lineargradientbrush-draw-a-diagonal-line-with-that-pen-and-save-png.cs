using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputPath = "gradient_line.png";

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics surface from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: fill background with white
                    graphics.Clear(Color.White);

                    // Create a linear gradient brush from top‑left to bottom‑right
                    using (var gradientBrush = new LinearGradientBrush(
                        new Point(0, 0),
                        new Point(width, height),
                        Color.Blue,
                        Color.Red))
                    {
                        // Build a pen that uses the gradient brush
                        using (var pen = new Pen(gradientBrush, 5f))
                        {
                            // Draw a diagonal line across the bitmap
                            graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                        }
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
