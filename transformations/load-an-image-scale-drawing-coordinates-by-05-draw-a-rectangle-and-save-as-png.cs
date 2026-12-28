using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the temporary folder (no absolute paths hard‑coded)
        string tempFolder = Path.GetTempPath();
        string sourcePath = Path.Combine(tempFolder, "sample_source.png");
        string resultPath = Path.Combine(tempFolder, "sample_result.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source image (200x200, light gray background)
        // -----------------------------------------------------------------
        using (var sourceBitmap = new Bitmap(200, 200))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background
                g.Clear(Color.LightGray);
            }

            // Save the source image (PNG format)
            sourceBitmap.Save(sourcePath, ImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the image, apply scaling, draw a rectangle, and save
        // -----------------------------------------------------------------
        using (var loadedImage = (Bitmap)Image.FromFile(sourcePath))
        {
            // Create a new bitmap to draw onto (same size as the loaded image)
            using (var resultBitmap = new Bitmap(loadedImage.Width, loadedImage.Height))
            {
                using (var graphics = Graphics.FromImage(resultBitmap))
                {
                    // Copy the original image onto the result bitmap
                    graphics.DrawImage(loadedImage, 0, 0, loadedImage.Width, loadedImage.Height);

                    // Scale drawing coordinates by 0.5 (both X and Y)
                    graphics.ScaleTransform(0.5f, 0.5f);

                    // Draw a rectangle using the built‑in blue pen.
                    // Because of the scaling, the rectangle will appear at half size.
                    graphics.DrawRectangle(Pens.Blue, 20, 20, 160, 160);
                }

                // Save the resulting image as PNG
                resultBitmap.Save(resultPath, ImageFormat.Png);
            }
        }

        // -----------------------------------------------------------------
        // Step 3: Verify that the output file exists and report its path
        // -----------------------------------------------------------------
        if (File.Exists(resultPath))
        {
            Console.WriteLine($"Result image saved successfully: {resultPath}");
        }
        else
        {
            Console.Error.WriteLine("Failed to create the result image.");
        }
    }
}
