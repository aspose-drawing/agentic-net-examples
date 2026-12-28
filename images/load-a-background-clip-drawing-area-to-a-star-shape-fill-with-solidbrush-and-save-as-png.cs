using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        try
        {
            // Define sizes and paths
            const int width = 400;
            const int height = 400;
            string currentDir = Directory.GetCurrentDirectory();
            string outputDir = Path.Combine(currentDir, "output");
            Directory.CreateDirectory(outputDir);

            string backgroundPath = Path.Combine(outputDir, "background.png");
            string resultPath = Path.Combine(outputDir, "star_clipped.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple background image (solid light blue)
            // -----------------------------------------------------------------
            using (var backgroundBmp = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(backgroundBmp))
                {
                    g.Clear(Color.LightBlue);
                }
                backgroundBmp.Save(backgroundPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the background, clip to a star shape and fill it
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(backgroundPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Create a 5‑point star path
                    PointF[] starPoints = CreateStarPoints(width, height, 5, 150f, 60f);
                    using (var starPath = new GraphicsPath())
                    {
                        starPath.AddPolygon(starPoints);

                        // Clip drawing to the star shape
                        graphics.SetClip(starPath, CombineMode.Replace);

                        // Fill the clipped area with a solid brush (gold)
                        using (var brush = new SolidBrush(Color.Gold))
                        {
                            // Because the clip is already set, filling the whole bitmap works,
                            // but we also demonstrate FillPath which respects the path directly.
                            graphics.FillPath(brush, starPath);
                        }

                        // Reset clipping (optional, not needed before saving)
                        graphics.ResetClip();
                    }
                }

                // Save the final image as PNG
                bitmap.Save(resultPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully created at: {resultPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    /// <summary>
    /// Generates the points of a regular star polygon.
    /// </summary>
    /// <param name="canvasWidth">Width of the canvas (used for centering).</param>
    /// <param name="canvasHeight">Height of the canvas (used for centering).</param>
    /// <param name="numPoints">Number of star points (e.g., 5 for a classic star).</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(int canvasWidth, int canvasHeight, int numPoints, float outerRadius, float innerRadius)
    {
        if (numPoints < 2) throw new ArgumentException("Star must have at least 2 points.", nameof(numPoints));

        PointF[] points = new PointF[numPoints * 2];
        float cx = canvasWidth / 2f;
        float cy = canvasHeight / 2f;
        double angleStep = Math.PI / numPoints; // half step because we alternate outer/inner

        // Start at the top (12 o'clock)
        double startAngle = -Math.PI / 2;

        for (int i = 0; i < points.Length; i++)
        {
            double angle = startAngle + i * angleStep;
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                cx + radius * (float)Math.Cos(angle),
                cy + radius * (float)Math.Sin(angle) // Y axis grows downwards
            );
        }

        return points;
    }
}
