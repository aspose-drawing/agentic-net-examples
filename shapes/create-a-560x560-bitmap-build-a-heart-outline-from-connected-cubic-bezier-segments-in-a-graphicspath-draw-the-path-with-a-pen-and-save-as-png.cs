using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Define output file path relative to the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "heart.png");

        try
        {
            const int canvasSize = 560;

            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(canvasSize, canvasSize))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Pen used for the outline.
                    using (var pen = new Pen(Color.Red, 4))
                    // Build the heart shape using two cubic Bézier curves.
                    using (var path = new GraphicsPath())
                    {
                        float w = canvasSize;
                        float h = canvasSize;
                        float cx = w / 2f;
                        float topY = h * 0.25f;
                        float bottomY = h * 0.75f;

                        // Points defining the Bézier segments.
                        PointF p0 = new PointF(cx, bottomY);                         // Bottom tip
                        PointF p1 = new PointF(cx - w * 0.5f, bottomY - h * 0.5f);   // Left control 1
                        PointF p2 = new PointF(cx - w * 0.5f, topY);                // Left control 2
                        PointF p3 = new PointF(cx, topY);                           // Top center
                        PointF p4 = new PointF(cx + w * 0.5f, topY);                // Right control 2
                        PointF p5 = new PointF(cx + w * 0.5f, bottomY - h * 0.5f);   // Right control 1
                        PointF p6 = new PointF(cx, bottomY);                        // Back to bottom tip

                        // Construct the path.
                        path.StartFigure();
                        path.AddBezier(p0, p1, p2, p3); // Left half
                        path.AddBezier(p3, p4, p5, p6); // Right half
                        path.CloseFigure();

                        // Draw the outline.
                        graphics.DrawPath(pen, path);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Heart outline saved to: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }
}
