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
        const string outputFile = "star.png";

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Build a 5‑point star using a GraphicsPath
                    using (var starPath = CreateStarPath(width, height, 5, 150, 60))
                    {
                        // Gradient brush that fills the star
                        using (var gradientBrush = new LinearGradientBrush(
                                   new Rectangle(0, 0, width, height),
                                   Color.Gold,
                                   Color.OrangeRed,
                                   LinearGradientMode.ForwardDiagonal))
                        {
                            graphics.FillPath(gradientBrush, starPath);
                        }

                        // Optional outline
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(outlinePen, starPath);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Star image successfully saved to \"{outputFile}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the star image:");
            Console.Error.WriteLine(ex.Message);
        }
    }

    /// <summary>
    /// Creates a GraphicsPath representing a regular star.
    /// </summary>
    /// <param name="canvasWidth">Width of the canvas (used for centering).</param>
    /// <param name="canvasHeight">Height of the canvas (used for centering).</param>
    /// <param name="points">Number of star points (e.g., 5).</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <returns>A GraphicsPath containing the star polygon.</returns>
    private static GraphicsPath CreateStarPath(int canvasWidth, int canvasHeight, int points, float outerRadius, float innerRadius)
    {
        if (points < 2)
            throw new ArgumentException("Star must have at least 2 points.", nameof(points));

        var path = new GraphicsPath();

        // Center of the canvas
        float cx = canvasWidth / 2f;
        float cy = canvasHeight / 2f;

        // Angle between points
        double step = Math.PI / points; // half of the full angle between outer points
        double angle = -Math.PI / 2;    // start at the top

        var starPoints = new PointF[points * 2];
        for (int i = 0; i < points * 2; i++)
        {
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            float x = cx + (float)(radius * Math.Cos(angle));
            float y = cy + (float)(radius * Math.Sin(angle));
            starPoints[i] = new PointF(x, y);
            angle += step;
        }

        path.AddPolygon(starPoints);
        return path;
    }
}
