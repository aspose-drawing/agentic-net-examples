using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "transformed_line.jpg");

        // Bitmap size
        const int width = 200;
        const int height = 200;

        // Create a fresh bitmap
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Apply coordinate system transformations:
                // 1. Move origin to the center of the bitmap
                // 2. Rotate 45 degrees
                // 3. Scale down to 50%
                graphics.TranslateTransform(width / 2f, height / 2f);
                graphics.RotateTransform(45);
                graphics.ScaleTransform(0.5f, 0.5f);

                // Draw a diagonal line using a blue pen
                using (var pen = new Pen(Color.Blue, 3))
                {
                    // Line from (-50, -50) to (50, 50) in the transformed coordinate system
                    graphics.DrawLine(pen, -50, -50, 50, 50);
                }
            }

            // Save the bitmap as a JPEG file
            bitmap.Save(outputPath, ImageFormat.Jpeg);
        }

        // Verify that the file was created and has content
        var fileInfo = new FileInfo(outputPath);
        if (fileInfo.Exists && fileInfo.Length > 0)
        {
            Console.WriteLine($"Image saved successfully: {outputPath} ({fileInfo.Length} bytes)");
        }
        else
        {
            Console.Error.WriteLine("Failed to save the JPEG image.");
            Environment.Exit(1);
        }
    }
}
