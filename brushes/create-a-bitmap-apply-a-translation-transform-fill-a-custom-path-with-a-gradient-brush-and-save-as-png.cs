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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "translated_gradient_path.png");

        // Create a bitmap to draw on
        using (Bitmap bitmap = new Bitmap(400, 400))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Improve rendering quality
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Apply a translation transform (move drawing origin by 50,50)
                graphics.TranslateTransform(50f, 50f);

                // Build a custom shape using GraphicsPath (a simple star-like polygon)
                using (GraphicsPath path = new GraphicsPath())
                {
                    PointF[] points = new PointF[]
                    {
                        new PointF(0f, 0f),
                        new PointF(100f, 0f),
                        new PointF(120f, 80f),
                        new PointF(50f, 130f),
                        new PointF(-20f, 80f)
                    };
                    path.AddPolygon(points);

                    // Create a linear gradient brush that spans the bounding rectangle of the shape
                    RectangleF brushBounds = new RectangleF(0f, 0f, 120f, 130f);
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        brushBounds,
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the custom path with the gradient brush
                        graphics.FillPath(gradientBrush, path);
                    }

                    // Optionally draw the outline of the path
                    using (Pen outlinePen = new Pen(Color.Black, 2f))
                    {
                        graphics.DrawPath(outlinePen, path);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
