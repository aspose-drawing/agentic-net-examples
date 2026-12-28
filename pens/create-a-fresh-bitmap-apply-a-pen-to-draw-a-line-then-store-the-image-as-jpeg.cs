using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define image size and output file name (relative path)
        const int width = 200;
        const int height = 100;
        string outputFile = "line.jpg";

        // Create a fresh bitmap, draw a line, and save as JPEG
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: clear background
                graphics.Clear(Color.White);

                // Create a pen (blue, 3 pixels wide) and draw a diagonal line
                using (var pen = new Pen(Color.Blue, 3))
                {
                    graphics.DrawLine(pen, 10, 10, width - 10, height - 10);
                }
            }

            // Save the bitmap as a JPEG file
            bitmap.Save(outputFile, ImageFormat.Jpeg);
        }

        // Verify that the file was created
        if (!File.Exists(outputFile))
        {
            Console.Error.WriteLine($"Error: The file '{outputFile}' was not created.");
            Environment.Exit(1);
        }

        // Load the saved JPEG to confirm it is a valid image and report its dimensions
        using (var savedImage = Image.FromFile(outputFile))
        {
            Console.WriteLine($"Successfully saved JPEG: {outputFile}");
            Console.WriteLine($"Dimensions: {savedImage.Width}x{savedImage.Height}");
            Console.WriteLine($"Pixel format: {savedImage.PixelFormat}");
        }
    }
}
