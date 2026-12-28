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
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "rotated_polygon.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple sample image that will be used as input.
        // -----------------------------------------------------------------
        using (var bitmap = new Bitmap(300, 300))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                // Draw a light gray ellipse as a background element
                graphics.FillEllipse(Brushes.LightGray, 50, 50, 200, 200);
            }

            // Save the sample image as PNG
            bitmap.Save(inputPath, ImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the image, rotate the drawing coordinates, draw a polygon.
        // -----------------------------------------------------------------
        using (var image = Image.FromFile(inputPath))
        {
            using (var graphics = Graphics.FromImage(image))
            {
                // High‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Rotate the coordinate system 15 degrees around the image centre
                float cx = image.Width / 2f;
                float cy = image.Height / 2f;
                graphics.TranslateTransform(cx, cy);
                graphics.RotateTransform(15);
                graphics.TranslateTransform(-cx, -cy);

                // Define a triangle (polygon) centred on the image
                PointF[] polygonPoints = new PointF[]
                {
                    new PointF(cx, cy - 80),   // top point
                    new PointF(cx - 70, cy + 50), // bottom‑left
                    new PointF(cx + 70, cy + 50)  // bottom‑right
                };

                // Draw the polygon with a blue pen (disposed after use)
                using (var pen = new Pen(Color.Blue, 2))
                {
                    graphics.DrawPolygon(pen, polygonPoints);
                }
            }

            // -----------------------------------------------------------------
            // Step 3: Save the modified image as PNG.
            // -----------------------------------------------------------------
            image.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image saved successfully to: {outputPath}");
    }
}
