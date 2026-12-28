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

        // Output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "translated_line.png");

        // Create bitmap and draw on it
        using (var bitmap = new Bitmap(width, height))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background for visibility
                graphics.Clear(Color.White);

                // Shift drawing origin
                graphics.TranslateTransform(50f, 50f);

                // Draw a horizontal line from the new origin
                using (var pen = new Pen(Color.Blue, 2f))
                {
                    graphics.DrawLine(pen, 0f, 0f, 100f, 0f);
                }
            }

            // Save as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify file creation
        if (File.Exists(outputPath))
        {
            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        else
        {
            throw new InvalidOperationException($"Failed to create the output image at '{outputPath}'.");
        }
    }
}
