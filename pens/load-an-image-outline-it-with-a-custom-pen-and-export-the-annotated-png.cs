using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define relative paths for the sample images
            string outputDir = Path.Combine("output");
            string inputPath = Path.Combine(outputDir, "input.png");
            string annotatedPath = Path.Combine(outputDir, "annotated.png");

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // -----------------------------------------------------------------
            // Step 1: Create a simple source image (a light‑blue ellipse on white)
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var graphics = Graphics.FromImage(sourceBitmap))
                {
                    graphics.Clear(Color.White);
                    using (var brush = new SolidBrush(Color.LightBlue))
                    {
                        graphics.FillEllipse(brush, 25, 25, 150, 150);
                    }
                }

                // Save the source image so we can load it later
                sourceBitmap.Save(inputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the image, outline it with a custom pen, and save as PNG
            // -----------------------------------------------------------------
            using (var image = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Create a red pen with a thickness of 5 pixels
                    using (var pen = new Pen(Color.Red, 5))
                    {
                        // Adjust the rectangle so the full pen width is visible inside the image bounds
                        float halfWidth = pen.Width / 2f;
                        var rect = new RectangleF(
                            halfWidth,
                            halfWidth,
                            image.Width - pen.Width,
                            image.Height - pen.Width);

                        graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                    }
                }

                // Save the annotated image as PNG
                image.Save(annotatedPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 3: Verify that the annotated file was created
            // -----------------------------------------------------------------
            if (File.Exists(annotatedPath))
            {
                Console.WriteLine($"Annotated image saved successfully to '{annotatedPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Failed to save the annotated image.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them and exit with an error code
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
