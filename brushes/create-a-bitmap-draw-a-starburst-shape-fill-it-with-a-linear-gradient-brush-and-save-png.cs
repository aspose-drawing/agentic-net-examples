using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const int spikes = 20; // number of star points (outer spikes)

        // Create a bitmap to draw on
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Black);

                // Center of the image
                var center = new PointF(width / 2f, height / 2f);
                // Outer radius (how far the spikes reach)
                float outerRadius = Math.Min(width, height) * 0.45f;
                // Inner radius (the inner vertices of the star)
                float innerRadius = outerRadius * 0.5f;

                // Build the starburst polygon (alternating outer/inner points)
                int pointCount = spikes * 2;
                var points = new PointF[pointCount];
                for (int i = 0; i < pointCount; i++)
                {
                    // Angle for this vertex (degrees)
                    float angleDeg = i * 180f / spikes; // 360° divided by pointCount
                    float angleRad = angleDeg * (float)Math.PI / 180f;
                    float radius = (i % 2 == 0) ? outerRadius : innerRadius;

                    points[i] = new PointF(
                        center.X + radius * (float)Math.Cos(angleRad),
                        center.Y + radius * (float)Math.Sin(angleRad));
                }

                // Create a path from the polygon points
                using (var starPath = new GraphicsPath())
                {
                    starPath.AddPolygon(points);

                    // Linear gradient brush from top‑left to bottom‑right
                    using (var gradientBrush = new LinearGradientBrush(
                               new PointF(0, 0),
                               new PointF(width, height),
                               Color.Yellow,
                               Color.Red))
                    {
                        // Fill the starburst shape
                        graphics.FillPath(gradientBrush, starPath);
                    }

                    // Optional outline to make the shape stand out
                    using (var outlinePen = new Pen(Color.White, 2))
                    {
                        graphics.DrawPath(outlinePen, starPath);
                    }
                }
            }

            // Save the bitmap as PNG
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "starburst.png");
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Starburst image saved to: {outputPath}");
        }
    }
}
