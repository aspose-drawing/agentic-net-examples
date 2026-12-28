using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file name (relative to the current working directory)
        const string outputFile = "cardinal_spline.png";

        // Create a bitmap to draw on
        using (var bitmap = new Bitmap(400, 300))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve rendering quality
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);

                // Fill a rectangular region with a solid brush
                using (var brush = new SolidBrush(Color.LightBlue))
                {
                    var fillRect = new Rectangle(50, 50, 300, 200);
                    graphics.FillRectangle(brush, fillRect);
                }

                // Define points for the cardinal spline
                PointF[] splinePoints = new PointF[]
                {
                    new PointF(60, 250),
                    new PointF(120, 80),
                    new PointF(200, 150),
                    new PointF(280, 70),
                    new PointF(340, 240)
                };

                // Draw the spline using a pen
                using (var pen = new Pen(Color.DarkRed, 3))
                {
                    // DrawCurve draws a cardinal spline through the points.
                    // Using default tension (0.5) which gives a smooth curve.
                    graphics.DrawCurve(pen, splinePoints);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Verify that the file was created
        if (System.IO.File.Exists(outputFile))
        {
            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
        }
        else
        {
            Console.Error.WriteLine($"Failed to create the image file '{outputFile}'.");
            // Throw to avoid silent success when the operation failed
            throw new InvalidOperationException("Image file was not created.");
        }
    }
}
