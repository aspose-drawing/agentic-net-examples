using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 300;
        const float rotationDegrees = 30f;
        const string outputFile = "star.png";

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Move origin to centre and rotate
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(rotationDegrees);

                    // Build a 5‑point star path centred at the origin
                    using (var starPath = CreateStarPath(5, 80f, 35f))
                    {
                        // Fill the star with a solid brush
                        using (var brush = new SolidBrush(Color.Gold))
                        {
                            graphics.FillPath(brush, starPath);
                        }

                        // Optional: draw the outline
                        using (var pen = new Pen(Color.DarkGoldenrod, 2))
                        {
                            graphics.DrawPath(pen, starPath);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Star image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred while creating the image: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }

    /// <summary>
    /// Creates a star-shaped GraphicsPath.
    /// </summary>
    /// <param name="points">Number of star points (e.g., 5).</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <returns>A GraphicsPath representing the star.</returns>
    private static GraphicsPath CreateStarPath(int points, float outerRadius, float innerRadius)
    {
        if (points < 2)
            throw new ArgumentException("Star must have at least 2 points.", nameof(points));

        var path = new GraphicsPath();
        var angleStep = Math.PI / points; // half of the full angle between outer points
        var startAngle = -Math.PI / 2; // start at the top

        var pts = new PointF[points * 2];
        for (int i = 0; i < points * 2; i++)
        {
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            double angle = startAngle + i * angleStep;
            float x = (float)(radius * Math.Cos(angle));
            float y = (float)(radius * Math.Sin(angle));
            pts[i] = new PointF(x, y);
        }

        path.AddPolygon(pts);
        path.CloseFigure();
        return path;
    }
}
