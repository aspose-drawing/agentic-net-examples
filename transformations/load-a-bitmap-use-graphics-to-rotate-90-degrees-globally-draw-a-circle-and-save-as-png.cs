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
            // Prepare directories
            string tempDir = Path.Combine(Directory.GetCurrentDirectory(), "temp");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(tempDir);
            Directory.CreateDirectory(outputDir);

            // Create a simple source bitmap (200x200) with a light gray background
            string sourcePath = Path.Combine(tempDir, "source.png");
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    using (var brush = new SolidBrush(Color.LightGray))
                    {
                        g.FillRectangle(brush, 0, 0, sourceBitmap.Width, sourceBitmap.Height);
                    }

                    // Draw a diagonal red line for visual reference
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        g.DrawLine(pen, 0, 0, sourceBitmap.Width, sourceBitmap.Height);
                    }
                }

                // Save the source image
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
            }

            // Load the bitmap we just created
            using (var original = new Bitmap(sourcePath))
            {
                // Create a new bitmap that will hold the rotated image (width/height swapped)
                using (var rotated = new Bitmap(original.Height, original.Width))
                {
                    using (var g = Graphics.FromImage(rotated))
                    {
                        // Set high quality rendering options
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                        // Move origin to center, rotate, then move back
                        g.TranslateTransform(rotated.Width / 2f, rotated.Height / 2f);
                        g.RotateTransform(90);
                        g.TranslateTransform(-original.Width / 2f, -original.Height / 2f);

                        // Draw the original image onto the transformed graphics surface
                        g.DrawImage(original, 0, 0, original.Width, original.Height);

                        // Draw a blue circle centered in the rotated image
                        int circleDiameter = Math.Min(rotated.Width, rotated.Height) / 2;
                        int circleX = (rotated.Width - circleDiameter) / 2;
                        int circleY = (rotated.Height - circleDiameter) / 2;

                        using (var pen = new Pen(Color.Blue))
                        {
                            g.DrawEllipse(pen, circleX, circleY, circleDiameter, circleDiameter);
                        }
                    }

                    // Save the final image as PNG
                    string outputPath = Path.Combine(outputDir, "rotated_with_circle.png");
                    rotated.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Successfully saved rotated image with circle to: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report error and rethrow
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
