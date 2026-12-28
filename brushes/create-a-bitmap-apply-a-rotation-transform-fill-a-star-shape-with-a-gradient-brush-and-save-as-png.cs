using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const float rotationDegrees = 30f;
        const string outputPath = "star.png";

        try
        {
            // Create a blank bitmap with a white background
            using (var bitmap = new Bitmap(width, height))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Apply rotation around the center of the image
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(rotationDegrees);
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Build a 5‑point star path
                    using (var starPath = CreateStarPath(width, height, 5, 0.5f))
                    {
                        // Define a linear gradient brush that spans the bounding rectangle of the star
                        var bounds = starPath.GetBounds();
                        using (var gradientBrush = new LinearGradientBrush(
                            bounds,
                            Color.Gold,
                            Color.OrangeRed,
                            LinearGradientMode.ForwardDiagonal))
                        {
                            // Fill the star
                            graphics.FillPath(gradientBrush, starPath);
                        }

                        // Optional: draw the outline
                        using (var pen = new Pen(Color.DarkRed, 2))
                        {
                            graphics.DrawPath(pen, starPath);
                        }
                    }
                }

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Star image saved successfully to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Creates a GraphicsPath representing a regular star shape.
    /// </summary>
    /// <param name="canvasWidth">Width of the canvas (used for centering).</param>
    /// <param name="canvasHeight">Height of the canvas (used for centering).</param>
    /// <param name="points">Number of star points (e.g., 5).</param>
    /// <param name="innerRadiusRatio">Ratio of inner radius to outer radius (0 &lt; ratio &lt; 1).</param>
    /// <returns>A GraphicsPath containing the star polygon.</returns>
    private static GraphicsPath CreateStarPath(int canvasWidth, int canvasHeight, int points, float innerRadiusRatio)
    {
        if (points < 2) throw new ArgumentException("Star must have at least 2 points.", nameof(points));
        if (innerRadiusRatio <= 0f || innerRadiusRatio >= 1f) throw new ArgumentException("Inner radius ratio must be between 0 and 1.", nameof(innerRadiusRatio));

        var path = new GraphicsPath();

        // Center of the canvas
        float cx = canvasWidth / 2f;
        float cy = canvasHeight / 2f;
        // Outer radius (leave some margin)
        float outerRadius = Math.Min(canvasWidth, canvasHeight) * 0.4f;
        float innerRadius = outerRadius * innerRadiusRatio;

        // Angle between points
        double step = Math.PI / points; // half step because we alternate outer/inner

        var pts = new PointF[points * 2];
        for (int i = 0; i < points * 2; i++)
        {
            double angle = i * step - Math.PI / 2; // start at top
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            float x = cx + (float)(radius * Math.Cos(angle));
            float y = cy + (float)(radius * Math.Sin(angle));
            pts[i] = new PointF(x, y);
        }

        path.AddPolygon(pts);
        path.CloseFigure();

        return path;
    }
}
