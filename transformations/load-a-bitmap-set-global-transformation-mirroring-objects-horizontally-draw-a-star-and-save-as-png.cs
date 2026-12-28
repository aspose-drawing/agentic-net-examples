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
        // Prepare a temporary folder for the demo files
        string tempFolder = Path.Combine(Directory.GetCurrentDirectory(), "temp");
        Directory.CreateDirectory(tempFolder);

        // Paths for the source and result images
        string sourcePath = Path.Combine(tempFolder, "source.png");
        string resultPath = Path.Combine(tempFolder, "mirrored_star.png");

        // -----------------------------------------------------------------
        // 1. Create a simple source bitmap (200x200) with a light background
        // -----------------------------------------------------------------
        using (var sourceBitmap = new Bitmap(200, 200))
        {
            using (Graphics g = Graphics.FromImage(sourceBitmap))
            {
                g.Clear(Color.LightGray);
                // Draw a simple rectangle to make the mirroring visible
                using (var rectPen = new Pen(Color.Blue, 3))
                {
                    g.DrawRectangle(rectPen, 30, 30, 140, 140);
                }
            }

            // Save the source bitmap as PNG
            sourceBitmap.Save(sourcePath, ImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // 2. Load the bitmap, apply a horizontal mirror transformation,
        //    draw a star, and save the result.
        // -----------------------------------------------------------------
        using (var bitmap = new Bitmap(sourcePath))
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Enable high-quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Apply a global horizontal mirror transformation.
                // Translate to the right edge, then scale X by -1.
                graphics.TranslateTransform(bitmap.Width, 0);
                graphics.ScaleTransform(-1, 1);

                // Define a 5‑point star centered in the image
                PointF[] starPoints = CreateStarPoints(
                    centerX: bitmap.Width / 2f,
                    centerY: bitmap.Height / 2f,
                    outerRadius: 80f,
                    innerRadius: 35f);

                using (var starPath = new GraphicsPath())
                {
                    starPath.AddPolygon(starPoints);

                    // Fill the star
                    using (var fillBrush = new SolidBrush(Color.Gold))
                    {
                        graphics.FillPath(fillBrush, starPath);
                    }

                    // Outline the star
                    using (var outlinePen = new Pen(Color.OrangeRed, 4))
                    {
                        graphics.DrawPath(outlinePen, starPath);
                    }
                }
            }

            // Save the transformed image as PNG
            bitmap.Save(resultPath, ImageFormat.Png);
        }

        Console.WriteLine($"Source image created at: {sourcePath}");
        Console.WriteLine($"Mirrored star image saved at: {resultPath}");
    }

    /// <summary>
    /// Generates the points of a regular 5‑point star.
    /// </summary>
    private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius)
    {
        const int numPoints = 5;
        PointF[] points = new PointF[numPoints * 2];
        double angle = -Math.PI / 2; // start at the top

        double step = Math.PI / numPoints; // 36 degrees

        for (int i = 0; i < points.Length; i++)
        {
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                centerX + (float)(radius * Math.Cos(angle)),
                centerY + (float)(radius * Math.Sin(angle)));
            angle += step;
        }

        return points;
    }
}
