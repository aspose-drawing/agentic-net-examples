using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string outputFile = "cardinal_spline.png";

        // Create a bitmap to draw on
        using (var bitmap = new Bitmap(800, 600))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // Fill background for better visibility
                using (var backgroundBrush = new SolidBrush(Color.White))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Sample points for the cardinal spline
                var points = new[]
                {
                    new PointF(100, 500),
                    new PointF(200, 100),
                    new PointF(300, 400),
                    new PointF(400, 150),
                    new PointF(500, 450),
                    new PointF(600, 200),
                    new PointF(700, 500)
                };

                // Draw the cardinal spline (DrawCurve uses a cardinal spline internally) with a blue pen
                using (var pen = new Pen(Color.Blue, 3))
                {
                    graphics.DrawCurve(pen, points);
                }

                // Draw the spline again on top with a red pen
                using (var pen = new Pen(Color.Red, 2))
                {
                    graphics.DrawCurve(pen, points);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        Console.WriteLine($"Cardinal spline image saved to '{outputFile}'.");
    }
}
