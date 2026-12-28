using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the program's working directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output_with_circle.png");

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple sample image locally
            // -------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height))
            {
                // Fill background
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.LightBlue);

                    // Draw a simple shape so we can see the effect
                    using (var pen = new Pen(Color.DarkGreen, 3))
                    {
                        g.DrawRectangle(pen, 20, 20, width - 40, height - 40);
                    }
                }

                // Save the sample image (BMP is fine for the intermediate step)
                bitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // -------------------------------------------------
            // Step 2: Load the image, draw a circle around it, and save as PNG
            // -------------------------------------------------
            using (var original = Image.FromFile(inputPath))
            {
                // Ensure we work with a Bitmap to allow drawing
                using (var bitmap = new Bitmap(original))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // Optional: improve rendering quality
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;

                        // Define a pen for the circle (custom color and width)
                        using (var circlePen = new Pen(Color.Red, 5))
                        {
                            // The circle will be drawn just inside the image bounds
                            // Subtract half the pen width to keep the whole stroke visible
                            float inset = circlePen.Width / 2f;
                            RectangleF circleRect = new RectangleF(
                                inset,
                                inset,
                                bitmap.Width - circlePen.Width,
                                bitmap.Height - circlePen.Width);

                            // Draw a full ellipse which, because width==height, is a circle
                            graphics.DrawEllipse(circlePen, circleRect);
                        }
                    }

                    // Save the result as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // -------------------------------------------------
            // Step 3: Verify output
            // -------------------------------------------------
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Success! Image with circle saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Error: Output file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors; do not swallow them
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Clean up intermediate file (optional)
            if (File.Exists(inputPath))
            {
                try { File.Delete(inputPath); } catch { /* ignore cleanup errors */ }
            }
        }
    }
}
