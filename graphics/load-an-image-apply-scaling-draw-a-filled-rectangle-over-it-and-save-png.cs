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
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // -------------------------------------------------
            // Step 1: Create a sample input image (200x200)
            // -------------------------------------------------
            using (var inputBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(inputBitmap))
                {
                    // Fill background
                    g.Clear(Color.LightBlue);

                    // Draw a dark blue ellipse
                    using (var pen = new Pen(Color.DarkBlue, 3))
                    {
                        g.DrawEllipse(pen, 20, 20, 160, 160);
                    }
                }

                // Save the bitmap as BMP (any format works for the demo)
                inputBitmap.Save(inputPath, ImageFormat.Bmp);
                Console.WriteLine($"Sample input image created at: {inputPath}");
            }

            // -------------------------------------------------
            // Step 2: Load the image, scale it, draw a rectangle, and save as PNG
            // -------------------------------------------------
            const int scaleFactor = 2; // 2× scaling

            using (var original = new Bitmap(inputPath))
            {
                int newWidth = original.Width * scaleFactor;
                int newHeight = original.Height * scaleFactor;

                using (var scaledBitmap = new Bitmap(newWidth, newHeight))
                {
                    using (var g = Graphics.FromImage(scaledBitmap))
                    {
                        // High‑quality scaling
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                        // Draw the original image scaled to the new size
                        g.DrawImage(
                            original,
                            new Rectangle(0, 0, newWidth, newHeight),
                            new Rectangle(0, 0, original.Width, original.Height),
                            GraphicsUnit.Pixel);

                        // Draw a semi‑transparent filled rectangle over the scaled image
                        using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red))) // 50% transparent red
                        {
                            var rect = new Rectangle(
                                newWidth / 4,
                                newHeight / 4,
                                newWidth / 2,
                                newHeight / 2);

                            g.FillRectangle(brush, rect);
                        }
                    }

                    // Save the final image as PNG
                    scaledBitmap.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Processed image saved as PNG at: {outputPath}");
                }
            }

            // -------------------------------------------------
            // Step 3: Verify the output
            // -------------------------------------------------
            if (File.Exists(outputPath))
            {
                using (var result = new Bitmap(outputPath))
                {
                    Console.WriteLine($"Output image dimensions: {result.Width}x{result.Height}");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: Output file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with error code
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
