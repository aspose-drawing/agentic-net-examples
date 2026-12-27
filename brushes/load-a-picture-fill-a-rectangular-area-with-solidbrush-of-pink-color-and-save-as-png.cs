using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define relative file paths
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        // Create a simple source bitmap if it does not already exist
        if (!File.Exists(sourcePath))
        {
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the whole image with a light background color
                    g.Clear(Color.LightBlue);
                }

                // Save the source bitmap as BMP (any format works for loading later)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            Console.WriteLine($"Created sample source image at: {sourcePath}");
        }

        // Load the picture, fill a rectangle with pink, and save as PNG
        using (var image = new Bitmap(sourcePath))
        {
            using (var graphics = Graphics.FromImage(image))
            {
                // Define the rectangle area to fill
                var rect = new Rectangle(50, 50, 100, 100);

                // Fill the rectangle with a pink solid brush
                using (var pinkBrush = new SolidBrush(Color.Pink))
                {
                    graphics.FillRectangle(pinkBrush, rect);
                }
            }

            // Save the modified image as PNG
            image.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Processed image saved as PNG at: {outputPath}");
    }
}
