using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file path
        string outputPath = Path.Combine(Environment.CurrentDirectory, "translated_shapes.png");

        const int width = 400;
        const int height = 300;

        // Create bitmap and graphics surface
        using (var bitmap = new Bitmap(width, height))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Fill background
            graphics.Clear(Color.LightGray);

            // Create shape paths
            using (var rectPath = new GraphicsPath())
            using (var ellipsePath = new GraphicsPath())
            using (var polygonPath = new GraphicsPath())
            {
                rectPath.AddRectangle(new Rectangle(0, 0, 100, 60));
                ellipsePath.AddEllipse(new Rectangle(0, 0, 80, 80));

                var trianglePoints = new[]
                {
                    new Point(0, 0),
                    new Point(100, 0),
                    new Point(50, 80)
                };
                polygonPath.AddPolygon(trianglePoints);

                // Translate shapes
                using (var translation = new Matrix())
                {
                    translation.Translate(150f, 100f);
                    rectPath.Transform(translation);
                    ellipsePath.Transform(translation);
                    polygonPath.Transform(translation);
                }

                // Fill shapes with semi‑transparent blue
                using (var fillBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                {
                    graphics.FillPath(fillBrush, rectPath);
                    graphics.FillPath(fillBrush, ellipsePath);
                    graphics.FillPath(fillBrush, polygonPath);
                }

                // Draw outlines
                graphics.DrawPath(Pens.Blue, rectPath);
                graphics.DrawPath(Pens.Blue, ellipsePath);
                graphics.DrawPath(Pens.Blue, polygonPath);
            }

            // Save as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image saved successfully to: {outputPath}");
    }
}
