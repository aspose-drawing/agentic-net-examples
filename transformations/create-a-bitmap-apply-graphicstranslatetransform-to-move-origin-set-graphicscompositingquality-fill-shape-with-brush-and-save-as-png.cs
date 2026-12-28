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
        const string outputPath = "translated_fill.png";

        // Create a new bitmap that will serve as the drawing surface.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Set a high‑quality compositing mode.
                graphics.CompositingQuality = CompositingQuality.HighQuality;

                // Move the origin of the coordinate system by (50, 50) pixels.
                graphics.TranslateTransform(50f, 50f);

                // Fill a rectangle that starts at the (now translated) origin.
                using (var brush = new SolidBrush(Color.FromArgb(255, 100, 150, 200))) // semi‑transparent blue
                {
                    graphics.FillRectangle(brush, 0, 0, 100, 100);
                }

                // Draw a thin black border so the translated rectangle is easy to see.
                using (var pen = new Pen(Color.Black, 2))
                {
                    graphics.DrawRectangle(pen, 0, 0, 100, 100);
                }
            }

            // Save the resulting image as a PNG file.
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Image successfully saved to \"{outputPath}\"");
        }
    }
}
