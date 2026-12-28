using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output path relative to the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "rectangles.png");

        try
        {
            const int width = 400;
            const int height = 300;

            // Create a new bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define three overlapping rectangles
                    var rectRed   = new Rectangle(50, 50, 200, 150);
                    var rectGreen = new Rectangle(150, 100, 200, 150);
                    var rectBlue  = new Rectangle(100, 180, 200, 100);

                    // Create semi‑transparent solid brushes
                    using (var brushRed   = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))   // 50% transparent red
                    using (var brushGreen = new SolidBrush(Color.FromArgb(128, 0, 255, 0)))   // 50% transparent green
                    using (var brushBlue  = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))   // 50% transparent blue
                    {
                        // Fill the rectangles; later ones will overlap earlier ones
                        graphics.FillRectangle(brushRed, rectRed);
                        graphics.FillRectangle(brushGreen, rectGreen);
                        graphics.FillRectangle(brushBlue, rectBlue);
                    }
                }

                // Save the bitmap as a PNG file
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
