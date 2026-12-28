using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current working directory
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.png");
        string destPath   = Path.Combine(Environment.CurrentDirectory, "scaled.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a sample source PNG bitmap programmatically
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    g.Clear(Color.White);

                    // Draw a blue ellipse
                    using (var pen = new Pen(Color.Blue, 5))
                    {
                        g.DrawEllipse(pen, 10, 10, 180, 180);
                    }

                    // Draw a semi‑transparent red rectangle
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        g.FillRectangle(brush, 50, 50, 100, 100);
                    }
                }

                // Save the source image as PNG
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
                Console.WriteLine($"Source image created at: {sourcePath}");
            }

            // ------------------------------------------------------------
            // 2. Load the source PNG bitmap
            // ------------------------------------------------------------
            using (var srcImage = new Bitmap(sourcePath))
            {
                // ------------------------------------------------------------
                // 3. Create destination bitmap (same size as source for simplicity)
                // ------------------------------------------------------------
                using (var destBitmap = new Bitmap(srcImage.Width, srcImage.Height))
                {
                    using (var g = Graphics.FromImage(destBitmap))
                    {
                        // Optional: fill background to see the scaling effect clearly
                        g.Clear(Color.LightGray);

                        // Scale graphics coordinates by 0.5 (both X and Y)
                        g.ScaleTransform(0.5f, 0.5f);

                        // Draw the source image using the scaled coordinate system
                        // The image will appear at half its original size.
                        g.DrawImage(srcImage, 0, 0, srcImage.Width, srcImage.Height);
                    }

                    // Save the scaled result as PNG
                    destBitmap.Save(destPath, ImageFormat.Png);
                    Console.WriteLine($"Scaled image saved at: {destPath}");
                }
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            // Report any error – do not swallow exceptions
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
