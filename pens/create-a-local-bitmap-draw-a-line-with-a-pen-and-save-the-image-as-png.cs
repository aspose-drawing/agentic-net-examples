using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "line.png");

        // Image dimensions
        const int imageWidth = 200;
        const int imageHeight = 200;

        try
        {
            // Create a bitmap and draw a line on it
            using (var bitmap = new Bitmap(imageWidth, imageHeight))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Create a pen (blue, 3 pixels wide)
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Draw a diagonal line from (10,10) to (width-10,height-10)
                        graphics.DrawLine(pen, 10, 10, imageWidth - 10, imageHeight - 10);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and can be loaded
            if (!File.Exists(outputPath))
            {
                Console.Error.WriteLine($"Error: The image file was not created at '{outputPath}'.");
                Environment.Exit(1);
            }

            using (var loadedImage = Image.FromFile(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
                Console.WriteLine($"Dimensions: {loadedImage.Width}x{loadedImage.Height}");
                Console.WriteLine($"Pixel format: {loadedImage.PixelFormat}");
            }
        }
        catch (Exception ex)
        {
            // Report exception and exit with error code
            Console.Error.WriteLine($"Exception occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
