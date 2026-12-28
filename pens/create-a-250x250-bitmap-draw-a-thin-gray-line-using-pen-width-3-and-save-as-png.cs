using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static int Main(string[] args)
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "line.png");

        try
        {
            // Create a 250x250 bitmap
            using (var bitmap = new Bitmap(250, 250))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: fill background with white for visibility
                    graphics.Clear(Color.White);

                    // Create a thin gray pen with width 3
                    using (var pen = new Pen(Color.Gray, 3))
                    {
                        // Draw a horizontal line across the middle of the image
                        // Coordinates are chosen to stay within the bitmap bounds
                        graphics.DrawLine(pen, 10, 125, 240, 125);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
                return 0; // success
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG file.");
                return 1; // failure
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            return 1; // failure
        }
    }
}
