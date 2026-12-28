using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define paths for the temporary PNG and final JPEG files
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        string pngPath = Path.Combine(outputDir, "sample.png");
        string jpegPath = Path.Combine(outputDir, "result.jpg");

        try
        {
            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // ------------------------------------------------------------
            // Step 1: Create a simple PNG image programmatically
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(200, 200))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);
                }

                // Save the bitmap as PNG
                bitmap.Save(pngPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 2: Load the PNG, draw a line, fill a shape, and save as JPEG
            // ------------------------------------------------------------
            using (var image = Image.FromFile(pngPath))
            {
                // Cast to Bitmap to allow drawing
                using (var bitmap = new Bitmap(image))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // Draw a red diagonal line
                        using (var pen = new Pen(Color.Red, 5))
                        {
                            graphics.DrawLine(pen, 10, 10, 190, 190);
                        }

                        // Fill a semi‑transparent blue rectangle
                        using (var brush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                        {
                            graphics.FillRectangle(brush, 50, 50, 100, 100);
                        }
                    }

                    // Save the modified image as JPEG
                    bitmap.Save(jpegPath, ImageFormat.Jpeg);
                }
            }

            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"PNG created at: {pngPath}");
            Console.WriteLine($"JPEG saved at: {jpegPath}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them silently
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.ExitCode = 1;
        }
    }
}
