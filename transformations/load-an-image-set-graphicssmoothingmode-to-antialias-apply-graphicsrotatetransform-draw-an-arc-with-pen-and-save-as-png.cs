using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Create a working folder in the temp directory
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        // Define file paths (relative to the working folder)
        string inputPath = Path.Combine(workFolder, "input.bmp");
        string outputPath = Path.Combine(workFolder, "output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source bitmap that we will later load.
        // -----------------------------------------------------------------
        const int width = 200;
        const int height = 200;

        using (var sourceBitmap = new Bitmap(width, height))
        {
            // Fill the bitmap with a light gray background
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                g.Clear(Color.LightGray);
            }

            // Save the bitmap to disk (BMP format is simple and supported)
            sourceBitmap.Save(inputPath, ImageFormat.Bmp);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the image, apply transformations, draw an arc, and save as PNG.
        // -----------------------------------------------------------------
        using (var image = Image.FromFile(inputPath))
        using (var graphics = Graphics.FromImage(image))
        using (var pen = new Pen(Color.Blue, 3))
        {
            // Enable anti‑aliasing for smoother lines and curves
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Rotate the whole drawing surface by 45 degrees around the image centre.
            graphics.TranslateTransform(image.Width / 2f, image.Height / 2f);
            graphics.RotateTransform(45f);
            graphics.TranslateTransform(-image.Width / 2f, -image.Height / 2f);

            // Define the rectangle that bounds the arc.
            var arcRect = new Rectangle(30, 30, 140, 140);

            // Draw an arc: start at 0 degrees, sweep 270 degrees.
            graphics.DrawArc(pen, arcRect, 0f, 270f);

            // Save the modified image as PNG.
            image.Save(outputPath, ImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // Step 3: Verify that the output file exists and report its location.
        // -----------------------------------------------------------------
        if (File.Exists(outputPath))
        {
            Console.WriteLine($"Arc image successfully saved to: {outputPath}");
        }
        else
        {
            // If the file was not created, throw an exception to avoid silent failure.
            throw new InvalidOperationException($"Failed to create the output PNG file at '{outputPath}'.");
        }
    }
}
