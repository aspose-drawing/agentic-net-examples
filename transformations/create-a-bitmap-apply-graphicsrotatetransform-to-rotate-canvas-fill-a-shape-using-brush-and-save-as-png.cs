using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputFile = "rotated_shape.png";

        // Create a bitmap with a 32‑bpp ARGB pixel format.
        using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
        {
            // Obtain a Graphics object for drawing.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill the background with white.
                graphics.Clear(Color.White);

                // Translate the origin to the center of the bitmap,
                // rotate the canvas, then translate back.
                graphics.TranslateTransform(width / 2f, height / 2f);
                graphics.RotateTransform(45f); // Rotate 45 degrees.
                graphics.TranslateTransform(-width / 2f, -height / 2f);

                // Create a solid brush to fill a shape.
                using (var brush = new SolidBrush(Color.CornflowerBlue))
                {
                    // Define a square centered in the bitmap.
                    int shapeSize = 100;
                    var rect = new Rectangle(
                        (width - shapeSize) / 2,
                        (height - shapeSize) / 2,
                        shapeSize,
                        shapeSize);

                    // Fill the rectangle with the brush.
                    graphics.FillRectangle(brush, rect);
                }
            }

            // Save the resulting image as PNG.
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Verify that the file was written.
        if (File.Exists(outputFile))
        {
            Console.WriteLine($"Image successfully saved to \"{outputFile}\".");
        }
        else
        {
            Console.Error.WriteLine($"Failed to save the image to \"{outputFile}\".");
            Environment.Exit(1);
        }
    }
}
