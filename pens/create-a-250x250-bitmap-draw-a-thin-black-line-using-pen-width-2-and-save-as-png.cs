using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "line.png");

        try
        {
            // Create a 250x250 bitmap
            using (var bitmap = new Bitmap(250, 250))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white for visibility
                    graphics.Clear(Color.White);

                    // Create a thin black pen with width 2
                    using (var pen = new Pen(Color.Black, 2f))
                    {
                        // Draw a line from the top‑left to the bottom‑right corner
                        graphics.DrawLine(pen, 0, 0, 250, 250);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any error and exit with a non‑zero code
            Console.Error.WriteLine($"Error while creating or saving the image: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
