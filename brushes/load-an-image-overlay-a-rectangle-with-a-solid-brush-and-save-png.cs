using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative directories for input and output
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string inputDir = Path.Combine(baseDir, "input");
        string outputDir = Path.Combine(baseDir, "output");

        Directory.CreateDirectory(inputDir);
        Directory.CreateDirectory(outputDir);

        string inputPath = Path.Combine(inputDir, "sample.png");
        string outputPath = Path.Combine(outputDir, "sample_with_rectangle.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a sample input image programmatically
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    // Fill background with a light color
                    g.Clear(Color.LightBlue);
                }

                // Save the created bitmap as PNG
                bitmap.Save(inputPath, ImageFormat.Png);
                Console.WriteLine($"Created sample image at: {inputPath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the image, draw a semi‑transparent rectangle, and save
            // -----------------------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define rectangle dimensions
                    var rect = new Rectangle(50, 50, 100, 100);

                    // Create a semi‑transparent red brush
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        graphics.FillRectangle(brush, rect);
                    }
                }

                // Save the modified image as PNG
                image.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Saved image with overlay at: {outputPath}");
            }

            // -----------------------------------------------------------------
            // Step 3: Verify that the output file exists and report its size
            // -----------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                Console.WriteLine($"Output file verified. Size: {fileInfo.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine("Error: Output file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report the exception and rethrow to signal failure
            Console.Error.WriteLine($"An exception occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
