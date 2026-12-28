using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative paths for the input JPEG and output PNG
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.jpg");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_with_line.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a sample JPEG image if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(inputPath))
            {
                using (var bitmap = new Bitmap(200, 200))
                {
                    using (var g = Graphics.FromImage(bitmap))
                    {
                        // Fill background with white
                        g.Clear(Color.White);

                        // Draw a simple light‑blue ellipse for visual interest
                        using (var brush = new SolidBrush(Color.LightBlue))
                        {
                            g.FillEllipse(brush, 50, 50, 100, 100);
                        }
                    }

                    // Save the bitmap as a JPEG file
                    bitmap.Save(inputPath, ImageFormat.Jpeg);
                }

                Console.WriteLine($"Created sample JPEG at: {inputPath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the JPEG, draw a thick brown line, and save as PNG.
            // -----------------------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Create a brown pen with a width of 9 pixels
                    using (var pen = new Pen(Color.Brown, 9))
                    {
                        // Draw a diagonal line from the top‑left to the bottom‑right corner
                        graphics.DrawLine(pen, 0, 0, image.Width, image.Height);
                    }
                }

                // Save the modified image as PNG
                image.Save(outputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 3: Verify that the PNG was created successfully.
            // -----------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Successfully saved PNG with line at: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Error: PNG file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with a non‑zero code.
            Console.Error.WriteLine($"Exception: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
