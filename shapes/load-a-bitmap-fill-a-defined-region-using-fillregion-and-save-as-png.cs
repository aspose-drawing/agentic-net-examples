using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Define file names relative to the current directory
        string baseDir = Directory.GetCurrentDirectory();
        string inputPath = Path.Combine(baseDir, "sample_input.bmp");
        string outputPath = Path.Combine(baseDir, "filled_output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a sample bitmap and save it as a BMP file.
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                // Fill the background with light gray
                using (var bgBrush = new SolidBrush(Color.LightGray))
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.FillRectangle(bgBrush, new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height));

                    // Draw a simple diagonal red line for visual reference
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        g.DrawLine(pen, 0, 0, sourceBitmap.Width, sourceBitmap.Height);
                    }
                }

                // Save the bitmap so we can load it later
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // ------------------------------------------------------------
            // Step 2: Load the bitmap, define a region, fill it, and save as PNG.
            // ------------------------------------------------------------
            using (var bitmap = (Bitmap)Image.FromFile(inputPath))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Define a rectangular region (e.g., a centered square)
                var regionRect = new Rectangle(50, 50, 100, 100);
                using (var region = new Region(regionRect))
                {
                    // Choose a semi‑transparent blue brush
                    using (var fillBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))
                    {
                        // Fill the defined region
                        graphics.FillRegion(fillBrush, region);
                    }
                }

                // Save the modified image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 3: Verify that the output file was created successfully.
            // ------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Success: Filled image saved to '{outputPath}' ({fileInfo.Length} bytes).");
                    return 0;
                }
                else
                {
                    Console.Error.WriteLine("Error: Output file was created but is empty.");
                    return 1;
                }
            }
            else
            {
                Console.Error.WriteLine("Error: Output file was not created.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Report unhandled exceptions and exit with a non‑zero code.
            Console.Error.WriteLine($"Unhandled exception: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
