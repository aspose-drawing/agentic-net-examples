using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names (relative to the current directory)
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputDir);

        string backgroundPath = Path.Combine(outputDir, "background.png");
        string resultPath = Path.Combine(outputDir, "star_clipped.png");

        const int width = 400;
        const int height = 400;

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple background image and save it to disk.
            // ------------------------------------------------------------
            using (var backgroundBmp = new Bitmap(width, height))
            using (var gBg = Graphics.FromImage(backgroundBmp))
            {
                // Fill with a light‑gray gradient for visual interest
                var rect = new Rectangle(0, 0, width, height);
                using (var brush = new LinearGradientBrush(
                    rect,
                    Color.LightGray,
                    Color.White,
                    LinearGradientMode.Vertical))
                {
                    gBg.FillRectangle(brush, rect);
                }

                // Save the background as PNG
                backgroundBmp.Save(backgroundPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // 2. Load the background image.
            // ------------------------------------------------------------
            using (var background = new Bitmap(backgroundPath))
            // ------------------------------------------------------------
            // 3. Create the output bitmap (same size as background).
            // ------------------------------------------------------------
            using (var outputBmp = new Bitmap(width, height))
            // ------------------------------------------------------------
            // 4. Obtain a Graphics object for drawing.
            // ------------------------------------------------------------
            using (var graphics = Graphics.FromImage(outputBmp))
            {
                // Draw the background onto the output bitmap
                graphics.DrawImage(background, 0, 0, width, height);

                // ------------------------------------------------------------
                // 5. Build a 5‑point star polygon.
                // ------------------------------------------------------------
                PointF[] starPoints = CreateStarPoints(
                    centerX: width / 2f,
                    centerY: height / 2f,
                    outerRadius: Math.Min(width, height) * 0.4f,
                    innerRadius: Math.Min(width, height) * 0.2f,
                    numPoints: 5);

                using (var starPath = new GraphicsPath())
                {
                    starPath.AddPolygon(starPoints);

                    // ------------------------------------------------------------
                    // 6. Clip the drawing area to the star shape.
                    // ------------------------------------------------------------
                    graphics.SetClip(starPath);

                    // ------------------------------------------------------------
                    // 7. Fill the clipped area with a solid brush.
                    // ------------------------------------------------------------
                    using (var solidBrush = new SolidBrush(Color.Gold))
                    {
                        graphics.FillRectangle(solidBrush, 0, 0, width, height);
                    }

                    // Reset clipping region (optional, as Graphics will be disposed)
                    graphics.ResetClip();
                }

                // ------------------------------------------------------------
                // 8. Save the final image as PNG.
                // ------------------------------------------------------------
                outputBmp.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully created: {resultPath}");
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero code.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Generates the points of a regular star polygon.
    /// </summary>
    /// <param name="centerX">X coordinate of the star centre.</param>
    /// <param name="centerY">Y coordinate of the star centre.</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="numPoints">Number of star points (e.g., 5).</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY,
        float outerRadius, float innerRadius, int numPoints)
    {
        if (numPoints < 2)
            throw new ArgumentException("Star must have at least 2 points.", nameof(numPoints));

        int totalVertices = numPoints * 2;
        PointF[] points = new PointF[totalVertices];
        double angleStep = Math.PI / numPoints; // half step because we alternate outer/inner

        for (int i = 0; i < totalVertices; i++)
        {
            double angle = i * angleStep - Math.PI / 2; // start at top
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                centerX + (float)(radius * Math.Cos(angle)),
                centerY + (float)(radius * Math.Sin(angle)));
        }

        return points;
    }
}
