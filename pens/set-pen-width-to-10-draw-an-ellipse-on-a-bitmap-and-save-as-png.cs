using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        // Define output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ellipse.png");

        try
        {
            // Create a 200x200 bitmap
            using (var bitmap = new Bitmap(200, 200))
            {
                // Fill background with white
                using (var bgGraphics = Graphics.FromImage(bitmap))
                {
                    bgGraphics.Clear(Color.White);
                }

                // Draw ellipse with a blue pen of width 10
                using (var graphics = Graphics.FromImage(bitmap))
                using (var pen = new Pen(Color.Blue, 10))
                {
                    var ellipseRect = new Rectangle(20, 20, 160, 160);
                    graphics.DrawEllipse(pen, ellipseRect);
                }

                // Save bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify file creation
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Ellipse image successfully saved to: {outputPath}");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Report unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
