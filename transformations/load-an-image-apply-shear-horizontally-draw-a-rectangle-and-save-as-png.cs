using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative paths for the source and result images
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string sourcePath = Path.Combine(baseDir, "source.png");
        string resultPath = Path.Combine(baseDir, "sheared_with_rectangle.png");

        // Step 1: Create a simple source image programmatically
        const int width = 200;
        const int height = 100;

        using (var sourceBitmap = new Bitmap(width, height))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background with a light color
                g.Clear(Color.LightGray);

                // Draw sample text
                using (var font = new Font("Arial", 16))
                {
                    g.DrawString("Sample", font, Brushes.Blue, new PointF(10, 35));
                }
            }

            // Save the source image as PNG
            sourceBitmap.Save(sourcePath, ImageFormat.Png);
        }

        // Step 2: Load the source image, apply horizontal shear, draw a rectangle, and save as PNG
        using (var original = new Bitmap(sourcePath))
        {
            // Create a destination bitmap with the same dimensions
            using (var transformed = new Bitmap(original.Width, original.Height))
            {
                using (var g = Graphics.FromImage(transformed))
                {
                    // Clear the canvas (optional, white background)
                    g.Clear(Color.White);

                    // Apply horizontal shear (shearX = 0.5, shearY = 0)
                    var shearMatrix = new Matrix();
                    shearMatrix.Shear(0.5f, 0f);
                    g.Transform = shearMatrix;

                    // Draw the original image onto the sheared graphics surface
                    g.DrawImage(original, new Point(0, 0));

                    // Reset transform so that subsequent drawing (rectangle) is not sheared
                    g.ResetTransform();

                    // Draw a blue rectangle around the original image bounds
                    g.DrawRectangle(Pens.Blue, 0, 0, original.Width - 1, original.Height - 1);
                }

                // Save the transformed image as PNG
                transformed.Save(resultPath, ImageFormat.Png);
            }
        }

        Console.WriteLine("Image processing completed successfully.");
        Console.WriteLine($"Source image:  {sourcePath}");
        Console.WriteLine($"Result image:  {resultPath}");
    }
}
