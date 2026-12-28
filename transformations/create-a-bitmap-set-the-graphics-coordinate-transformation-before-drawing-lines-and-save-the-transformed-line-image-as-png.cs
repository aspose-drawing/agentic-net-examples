using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "transformed_line.png");

        // Create a bitmap to hold the drawing.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics object from the bitmap.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white.
                graphics.Clear(Color.White);

                // Apply coordinate transformation:
                // 1. Move origin to centre.
                // 2. Rotate 45 degrees.
                // 3. Move origin back.
                graphics.TranslateTransform(width / 2f, height / 2f);
                graphics.RotateTransform(45f);
                graphics.TranslateTransform(-width / 2f, -height / 2f);

                // Draw a horizontal line (will appear rotated).
                using (var pen = new Pen(Color.Blue, 3))
                {
                    graphics.DrawLine(pen, 50, height / 2, width - 50, height / 2);
                }
            }

            // Save the bitmap as PNG.
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        Console.WriteLine($"Image saved successfully to: {outputFile}");
    }
}
