using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputPath = "output.png";

        // Create a bitmap that will hold the drawing
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // Clear background
                graphics.Clear(Color.White);

                // ----- Apply a horizontal flip transformation -----
                // Move origin to the vertical centre line, flip, then move back
                graphics.TranslateTransform(width / 2f, 0);
                graphics.ScaleTransform(-1, 1);
                graphics.TranslateTransform(-width / 2f, 0);

                // ----- Draw overlapping shapes with gradient brushes -----

                // First shape: rectangle with a horizontal red‑to‑blue gradient
                var rect = new Rectangle(50, 50, 200, 150);
                using (var rectBrush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(255, 255, 0, 0),   // Red
                    Color.FromArgb(255, 0, 0, 255),   // Blue
                    LinearGradientMode.Horizontal))
                {
                    graphics.FillRectangle(rectBrush, rect);
                }

                // Second shape: ellipse overlapping the rectangle with a vertical green‑to‑yellow gradient
                var ellipseRect = new Rectangle(150, 100, 200, 150);
                using (var ellipseBrush = new LinearGradientBrush(
                    ellipseRect,
                    Color.FromArgb(255, 0, 255, 0),   // Green
                    Color.FromArgb(255, 255, 255, 0), // Yellow
                    LinearGradientMode.Vertical))
                {
                    graphics.FillEllipse(ellipseBrush, ellipseRect);
                }

                // Optional: draw outlines to emphasize the shapes
                using (var pen = new Pen(Color.Black, 2))
                {
                    graphics.DrawRectangle(pen, rect);
                    graphics.DrawEllipse(pen, ellipseRect);
                }
            }

            // Save the resulting image as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Image successfully saved to \"{outputPath}\"");
        }
    }
}
