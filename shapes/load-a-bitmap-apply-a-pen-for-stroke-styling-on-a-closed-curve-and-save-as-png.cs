using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory (no absolute paths)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        // Step 1: Create a simple bitmap and save it as a BMP file (the source image)
        const int width = 200;
        const int height = 200;

        using (var sourceBitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb))
        using (var g = Graphics.FromImage(sourceBitmap))
        {
            // Fill background with white
            g.Clear(Color.White);

            // Draw a light gray ellipse for visual reference
            using (var brush = new SolidBrush(Color.LightGray))
            {
                g.FillEllipse(brush, 20, 20, width - 40, height - 40);
            }

            // Save the bitmap as BMP – this will be the file we later load
            sourceBitmap.Save(inputPath, ImageFormat.Bmp);
        }

        // Step 2: Load the bitmap we just created and draw a styled closed curve
        using (var bitmap = new Bitmap(inputPath))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Define points for a closed curve (a simple diamond shape)
            PointF[] points = new PointF[]
            {
                new PointF(50f, 150f),
                new PointF(150f, 150f),
                new PointF(150f, 50f),
                new PointF(50f, 50f),
                new PointF(50f, 150f) // repeat first point to close the shape
            };

            // Create a pen with custom styling
            using (var pen = new Pen(Color.Red, 3))
            {
                pen.DashStyle = DashStyle.DashDot;
                pen.LineJoin = LineJoin.Round;

                // Draw the cardinal spline through the points
                graphics.DrawCurve(pen, points);

                // Explicitly close the shape (optional, as the last point matches the first)
                graphics.DrawLine(pen, points[points.Length - 2], points[0]);
            }

            // Step 3: Save the modified bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Input bitmap created at: {inputPath}");
        Console.WriteLine($"Output PNG with styled closed curve saved at: {outputPath}");
    }
}
