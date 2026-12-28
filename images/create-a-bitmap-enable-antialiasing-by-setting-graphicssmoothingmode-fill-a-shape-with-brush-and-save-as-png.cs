using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "antialiased_shape.png");

        try
        {
            // Create a new bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Enable antialiasing for smoother edges
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Create a solid brush (e.g., DodgerBlue)
                    using (var brush = new SolidBrush(Color.FromArgb(255, 30, 144, 255)))
                    {
                        // Define an ellipse that fits nicely within the bitmap
                        int ellipseWidth = 150;
                        int ellipseHeight = 150;
                        int x = (width - ellipseWidth) / 2;
                        int y = (height - ellipseHeight) / 2;

                        // Fill the ellipse with the brush
                        graphics.FillEllipse(brush, x, y, ellipseWidth, ellipseHeight);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and report its dimensions
            if (File.Exists(outputPath))
            {
                using (var img = Image.FromFile(outputPath))
                {
                    Console.WriteLine($"Image saved successfully: {outputPath}");
                    Console.WriteLine($"Dimensions: {img.Width}x{img.Height}");
                }
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
