using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image size
        const int width = 400;
        const int height = 400;

        // Prepare output path (relative to the current directory)
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "gradient.png");

        // Create a bitmap, draw with a diagonal linear gradient, and save as PNG
        using (var bitmap = new Bitmap(width, height))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Define the full image rectangle
            var rect = new Rectangle(0, 0, width, height);

            // Create a diagonal linear gradient brush (45 degrees)
            using (var gradientBrush = new LinearGradientBrush(
                       rect,
                       Color.Blue,   // start color
                       Color.Red,    // end color
                       45f))         // angle in degrees
            {
                // Fill the rectangle with the gradient
                graphics.FillRectangle(gradientBrush, rect);
            }

            // Save the bitmap as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Verify that the file was created and has content
        if (File.Exists(outputFile))
        {
            var fileInfo = new FileInfo(outputFile);
            if (fileInfo.Length > 0)
            {
                Console.WriteLine($"Image successfully saved to '{outputFile}'. Size: {fileInfo.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine($"Error: The file '{outputFile}' was created but is empty.");
                Environment.Exit(1);
            }
        }
        else
        {
            Console.Error.WriteLine($"Error: Failed to create the file '{outputFile}'.");
            Environment.Exit(1);
        }
    }
}
