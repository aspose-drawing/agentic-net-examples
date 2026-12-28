using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative file names
        const string inputFile = "sample_input.bmp";
        const string outputFile = "sample_output.png";

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple input bitmap (white background)
            // ------------------------------------------------------------
            CreateSampleInputBitmap(inputFile, 300, 300);

            // ------------------------------------------------------------
            // Step 2: Load the bitmap, draw arcs with anti‑aliasing, save as PNG
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(inputFile))
            {
                // Create a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable high‑quality anti‑aliasing
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define a pen for drawing arcs
                    using (var pen = new Pen(Color.Blue, 4))
                    {
                        // Draw three arcs with different positions and angles
                        graphics.DrawArc(pen, new Rectangle(20, 20, 260, 260), 0, 120);
                        graphics.DrawArc(pen, new Rectangle(40, 40, 220, 220), 150, 180);
                        graphics.DrawArc(pen, new Rectangle(60, 60, 180, 180), 300, 90);
                    }
                }

                // Save the modified bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 3: Verify that the output file was created successfully
            // ------------------------------------------------------------
            if (File.Exists(outputFile))
            {
                var fileInfo = new FileInfo(outputFile);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Success: '{outputFile}' created ({fileInfo.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"Error: Output file '{outputFile}' is empty.");
                    Environment.Exit(1);
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: Output file '{outputFile}' was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with error code
            Console.Error.WriteLine($"Exception: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Creates a simple bitmap file with a solid white background.
    /// </summary>
    /// <param name="path">Relative path where the bitmap will be saved.</param>
    /// <param name="width">Width of the bitmap in pixels.</param>
    /// <param name="height">Height of the bitmap in pixels.</param>
    private static void CreateSampleInputBitmap(string path, int width, int height)
    {
        using (var bmp = new Bitmap(width, height))
        {
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
            }

            // Save as BMP (any format works for the subsequent load)
            bmp.Save(path, ImageFormat.Bmp);
        }

        // Simple sanity check
        if (!File.Exists(path) || new FileInfo(path).Length == 0)
        {
            throw new InvalidOperationException($"Failed to create sample input bitmap at '{path}'.");
        }
    }
}
