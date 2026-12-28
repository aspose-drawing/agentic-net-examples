using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string originalPath = Path.Combine(Directory.GetCurrentDirectory(), "original.png");
        string updatedPath = Path.Combine(Directory.GetCurrentDirectory(), "updated.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple PNG image to work with (if it doesn't exist)
            // ------------------------------------------------------------
            if (!File.Exists(originalPath))
            {
                using (var bmp = new Bitmap(200, 200))
                {
                    using (var g = Graphics.FromImage(bmp))
                    {
                        // Fill the background with a light colour
                        g.Clear(Color.LightBlue);
                    }

                    // Save as PNG
                    bmp.Save(originalPath, ImageFormat.Png);
                }

                Console.WriteLine($"Sample image created at: {originalPath}");
            }
            else
            {
                Console.WriteLine($"Sample image already exists at: {originalPath}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the PNG, set CompositingMode, draw a semi‑transparent shape
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(originalPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Explicitly set the compositing mode to SourceOver (default, but shown for clarity)
                    graphics.CompositingMode = CompositingMode.SourceOver;

                    // Create a semi‑transparent red brush (50% opacity)
                    using (var semiTransparentBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        // Define the shape bounds (an ellipse centered in the image)
                        var ellipseRect = new Rectangle(50, 50, 100, 100);

                        // Fill the ellipse
                        graphics.FillEllipse(semiTransparentBrush, ellipseRect);
                    }
                }

                // ------------------------------------------------------------
                // Step 3: Save the modified image
                // ------------------------------------------------------------
                bitmap.Save(updatedPath, ImageFormat.Png);
            }

            Console.WriteLine($"Updated image saved at: {updatedPath}");
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow them
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
