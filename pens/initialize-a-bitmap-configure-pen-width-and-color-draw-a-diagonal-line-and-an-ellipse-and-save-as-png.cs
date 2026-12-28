using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Define output file path (relative to the current directory)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // Image dimensions
            const int width = 200;
            const int height = 200;

            // Create a new bitmap with a 32‑bit ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Configure a blue pen with a width of 5 pixels
                    using (var pen = new Pen(Color.Blue, 5))
                    {
                        // Draw a diagonal line from top‑left to bottom‑right
                        graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                    }

                    // Configure a semi‑transparent red brush for the ellipse
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        // Define ellipse bounds (centered)
                        int ellipseX = width / 4;
                        int ellipseY = height / 4;
                        int ellipseWidth = width / 2;
                        int ellipseHeight = height / 2;

                        // Draw the filled ellipse
                        graphics.FillEllipse(brush, ellipseX, ellipseY, ellipseWidth, ellipseHeight);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and rethrow
            Console.Error.WriteLine($"Unhandled exception: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
