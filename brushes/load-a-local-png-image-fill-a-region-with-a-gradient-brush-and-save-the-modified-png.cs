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
            // Define file paths relative to the current directory
            string inputPath = Path.Combine(Environment.CurrentDirectory, "input.png");
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a sample PNG image to work with (if it does not exist)
            // -----------------------------------------------------------------
            if (!File.Exists(inputPath))
            {
                using (var sampleBitmap = new Bitmap(200, 200))
                {
                    using (var g = Graphics.FromImage(sampleBitmap))
                    {
                        // Fill background
                        g.Clear(Color.LightGray);

                        // Draw a simple border
                        using (var pen = new Pen(Color.DarkGray, 2))
                        {
                            g.DrawRectangle(pen, 0, 0, sampleBitmap.Width - 1, sampleBitmap.Height - 1);
                        }
                    }

                    // Save the sample image as PNG
                    sampleBitmap.Save(inputPath, ImageFormat.Png);
                    Console.WriteLine($"Sample input image created at '{inputPath}'.");
                }
            }
            else
            {
                Console.WriteLine($"Input image already exists at '{inputPath}'.");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the PNG, fill a region with a gradient, and save it
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define the rectangle region to fill (centered)
                    var rect = new RectangleF(50, 50, 100, 100);

                    // Create a linear gradient brush (blue to red, diagonal)
                    using (var gradientBrush = new LinearGradientBrush(
                        rect,
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the rectangle with the gradient
                        graphics.FillRectangle(gradientBrush, rect);
                    }
                }

                // Save the modified bitmap as a new PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Modified image saved to '{outputPath}'.");
            }

            // -----------------------------------------------------------------
            // Step 3: Verify that the output file was created successfully
            // -----------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"Verification: Output file size = {info.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine("Verification failed: Output file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
