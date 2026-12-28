using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define bitmap dimensions
        const int width = 200;
        const int height = 200;

        // Determine a safe relative output path
        string outputFileName = "diagonal.png";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

        // Create a new bitmap, draw a thick diagonal line, and save as PNG
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object for the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white for visibility
                graphics.Clear(Color.White);

                // Create a blue pen with a thickness of 10 pixels
                using (var pen = new Pen(Color.Blue, 10))
                {
                    // Draw from top‑left to bottom‑right
                    graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created successfully
        if (File.Exists(outputPath))
        {
            var info = new FileInfo(outputPath);
            Console.WriteLine($"Image saved successfully: {outputPath}");
            Console.WriteLine($"File size: {info.Length} bytes");
        }
        else
        {
            // Let the failure be evident; do not swallow the error
            throw new FileNotFoundException("Failed to create the PNG image.", outputPath);
        }
    }
}
