using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image dimensions
        const int width = 200;
        const int height = 200;

        // Create a bitmap that will serve as the canvas
        using (var bitmap = new Bitmap(width, height))
        {
            // Fill the background with white so the circle is visible
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);

                // Create a blue pen with a width of 8
                using (var pen = new Pen(Color.Blue, 8))
                {
                    // Define the bounding rectangle for the circle (ellipse with equal width/height)
                    var rect = new RectangleF(10, 10, width - 20, height - 20);

                    // Draw the circle
                    g.DrawEllipse(pen, rect);
                }
            }

            // Determine output path (relative to the current directory)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "circle.png");

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Circle image successfully saved to: {outputPath}");
            }
            else
            {
                // This should never happen; if it does, raise an error
                throw new IOException($"Failed to create the output file at {outputPath}");
            }
        }
    }
}
