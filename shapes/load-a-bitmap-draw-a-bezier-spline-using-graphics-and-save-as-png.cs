using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.bmp";
        const string outputPath = "bezier.png";

        try
        {
            // Step 1: Create a simple bitmap and save it as a BMP file.
            using (var bitmap = new Bitmap(400, 300, PixelFormat.Format24bppRgb))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                }

                bitmap.Save(inputPath, ImageFormat.Bmp);
                Console.WriteLine($"Created input bitmap: {inputPath}");
            }

            // Step 2: Load the bitmap, draw a Bézier spline, and save as PNG.
            using (var bitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Define four points for the Bézier curve.
                        var pt1 = new PointF(50f, 250f);   // Start point
                        var pt2 = new PointF(150f, 50f);   // First control point
                        var pt3 = new PointF(250f, 250f);  // Second control point
                        var pt4 = new PointF(350f, 50f);   // End point

                        graphics.DrawBezier(pen, pt1, pt2, pt3, pt4);
                    }
                }

                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Bezier spline drawn and saved as PNG: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
