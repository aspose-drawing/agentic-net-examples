using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputPath = "diagonal_line.png";

        // Create a bitmap that will hold the drawing.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: fill the background with white.
                graphics.Clear(Color.White);

                // Create a blue pen with a visible thickness.
                using (var pen = new Pen(Color.Blue, 5))
                {
                    // Draw a diagonal line from the top‑left to the bottom‑right corner.
                    graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                }
            }

            // Save the resulting image as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to '{outputPath}'.");
    }
}
