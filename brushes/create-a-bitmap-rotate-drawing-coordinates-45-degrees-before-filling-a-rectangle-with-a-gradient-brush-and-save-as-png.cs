using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "rotated_gradient.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Rotate the coordinate system 45 degrees around the bitmap centre
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45);
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Define a linear gradient brush (blue → red) covering the whole bitmap
                    using (var gradientBrush = new LinearGradientBrush(
                               new Rectangle(0, 0, width, height),
                               Color.Blue,
                               Color.Red,
                               LinearGradientMode.Horizontal))
                    {
                        // Fill a rectangle with the gradient brush
                        var rect = new Rectangle(50, 50, 100, 100);
                        graphics.FillRectangle(gradientBrush, rect);
                    }

                    // Optional: draw a black border around the same rectangle
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        var rect = new Rectangle(50, 50, 100, 100);
                        graphics.DrawRectangle(pen, rect);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");

            // Verify that the file was created and is not empty
            var fileInfo = new FileInfo(outputPath);
            if (!fileInfo.Exists || fileInfo.Length == 0)
            {
                throw new InvalidOperationException("The PNG file was not created correctly.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow the exception; rethrow after logging
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            throw;
        }
    }
}
