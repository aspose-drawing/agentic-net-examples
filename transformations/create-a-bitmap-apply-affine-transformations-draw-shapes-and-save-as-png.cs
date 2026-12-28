using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "transformed_shapes.png");

        // Create a bitmap to draw on
        using (var bitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
        {
            // Create a graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Fill background
                using (var backgroundBrush = new SolidBrush(Color.White))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Set up an affine transformation:
                // 1. Translate to center
                // 2. Rotate 45 degrees
                // 3. Scale 0.8 on X and 1.2 on Y
                // 4. Translate back
                var transform = new Matrix();
                transform.Translate(bitmap.Width / 2f, bitmap.Height / 2f);
                transform.Rotate(45f);
                transform.Scale(0.8f, 1.2f);
                transform.Translate(-bitmap.Width / 2f, -bitmap.Height / 2f);
                graphics.Transform = transform;

                // Draw a filled rectangle
                using (var rectBrush = new SolidBrush(Color.FromArgb(180, Color.LightBlue)))
                using (var rectPen = new Pen(Color.DarkBlue, 3))
                {
                    var rect = new Rectangle(50, 50, 300, 200);
                    graphics.FillRectangle(rectBrush, rect);
                    graphics.DrawRectangle(rectPen, rect);
                }

                // Draw an ellipse
                using (var ellipseBrush = new SolidBrush(Color.FromArgb(150, Color.Orange)))
                using (var ellipsePen = new Pen(Color.DarkOrange, 2))
                {
                    var ellipseRect = new Rectangle(100, 150, 200, 150);
                    graphics.FillEllipse(ellipseBrush, ellipseRect);
                    graphics.DrawEllipse(ellipsePen, ellipseRect);
                }

                // Draw a diagonal line
                using (var linePen = new Pen(Color.Green, 4))
                {
                    graphics.DrawLine(linePen, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Draw a polygon (triangle)
                using (var polyBrush = new SolidBrush(Color.FromArgb(120, Color.Purple)))
                using (var polyPen = new Pen(Color.Purple, 2))
                {
                    PointF[] points = {
                        new PointF(200, 30),
                        new PointF(350, 350),
                        new PointF(50, 350)
                    };
                    graphics.FillPolygon(polyBrush, points);
                    graphics.DrawPolygon(polyPen, points);
                }

                // Reset transformation for any further drawing (optional)
                graphics.ResetTransform();
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
