using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "transformed_spline.png");

        // Create a bitmap to draw on (400x400 pixels, 32bpp ARGB)
        using (var bitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Clear background to white
            graphics.Clear(Color.White);

            // Set up a transformation matrix:
            // 1. Translate the origin to the center of the bitmap
            // 2. Rotate 45 degrees clockwise
            // 3. Scale X by 1.5 and Y by 0.8
            using (var transform = new Matrix())
            {
                transform.Translate(bitmap.Width / 2f, bitmap.Height / 2f);
                transform.Rotate(45f);
                transform.Scale(1.5f, 0.8f);
                graphics.Transform = transform;
            }

            // Define points for the cardinal spline (relative to the transformed coordinate system)
            PointF[] points = new PointF[]
            {
                new PointF(-100f, -50f),
                new PointF(-50f,  80f),
                new PointF(  0f, -80f),
                new PointF( 50f,  60f),
                new PointF(100f, -30f)
            };

            // Draw the cardinal spline with default tension (0.5)
            using (var pen = new Pen(Color.Blue, 3))
            {
                graphics.DrawCurve(pen, points);
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created
        if (File.Exists(outputPath))
        {
            Console.WriteLine($"Transformed spline saved successfully to: {outputPath}");
        }
        else
        {
            // Let the failure be visible; do not swallow the error
            throw new FileNotFoundException("Failed to save the transformed spline image.", outputPath);
        }
    }
}
