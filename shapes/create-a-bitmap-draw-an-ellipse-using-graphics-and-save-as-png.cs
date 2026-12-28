using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file path
        const string outputFile = "ellipse.png";

        // Remove any existing file
        if (File.Exists(outputFile))
        {
            File.Delete(outputFile);
        }

        // Create bitmap, draw ellipse, and save as PNG
        using (var bitmap = new Bitmap(200, 200))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Enable anti-aliasing for smoother edges
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Fill ellipse with solid blue brush
                using (var brush = new SolidBrush(Color.Blue))
                {
                    graphics.FillEllipse(brush, 10f, 10f, 180f, 180f);
                }
            }

            // Save the image
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Verify file creation
        if (File.Exists(outputFile))
        {
            Console.WriteLine($"Ellipse image saved successfully to '{outputFile}'.");
        }
        else
        {
            throw new InvalidOperationException($"Failed to create the output file '{outputFile}'.");
        }
    }
}
