using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "vertical_line.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Create a blue pen with a reasonable thickness
                    using (var pen = new Pen(Color.Blue, 5))
                    {
                        // Draw a vertical line down the centre of the image
                        int x = width / 2;
                        graphics.DrawLine(pen, x, 0, x, height);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written and report its properties
            if (File.Exists(outputPath))
            {
                using (var img = Image.FromFile(outputPath))
                {
                    Console.WriteLine($"Image saved successfully: {outputPath}");
                    Console.WriteLine($"Dimensions: {img.Width}x{img.Height}");
                    Console.WriteLine($"Pixel format: {img.PixelFormat}");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them
            Console.Error.WriteLine($"Exception: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
