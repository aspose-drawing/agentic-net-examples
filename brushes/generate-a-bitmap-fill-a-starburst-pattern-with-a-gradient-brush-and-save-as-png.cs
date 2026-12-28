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
        const string outputFileName = "starburst.png";

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Build a 5‑point star (10 points alternating outer/inner)
                    PointF[] starPoints = CreateStarPoints(
                        centerX: width / 2f,
                        centerY: height / 2f,
                        outerRadius: Math.Min(width, height) * 0.4f,
                        innerRadius: Math.Min(width, height) * 0.2f,
                        points: 5);

                    // Create a path that represents the star shape
                    using (var starPath = new GraphicsPath())
                    {
                        starPath.AddPolygon(starPoints);

                        // Create a radial gradient (PathGradientBrush) for the star
                        using (var gradientBrush = new PathGradientBrush(starPath))
                        {
                            gradientBrush.CenterColor = Color.FromArgb(255, 255, 255, 0); // bright yellow
                            gradientBrush.SurroundColors = new[]
                            {
                                Color.FromArgb(255, 255, 0, 0), // red
                                Color.FromArgb(255, 0, 0, 255)  // blue
                            };
                            // Fill the star with the gradient
                            graphics.FillPath(gradientBrush, starPath);
                        }

                        // Optional: draw a thin black outline around the star
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(outlinePen, starPath);
                        }
                    }
                }

                // Save the result as PNG using Aspose.Drawing's ImageFormat
                bitmap.Save(outputFileName, ImageFormat.Png);
                Console.WriteLine($"Starburst image saved successfully to \"{outputFileName}\".");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred while creating the starburst image: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Generates the points of a regular star shape.
    /// </summary>
    /// <param name="centerX">X coordinate of the star centre.</param>
    /// <param name="centerY">Y coordinate of the star centre.</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="points">Number of star points (e.g., 5 for a classic star).</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius, int points)
    {
        if (points < 2) throw new ArgumentException("Star must have at least 2 points.", nameof(points));

        int totalVertices = points * 2;
        PointF[] result = new PointF[totalVertices];
        double angle = -Math.PI / 2; // start at the top

        for (int i = 0; i < totalVertices; i++)
        {
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            result[i] = new PointF(
                centerX + radius * (float)Math.Cos(angle),
                centerY + radius * (float)Math.Sin(angle));
            angle += Math.PI / points;
        }

        return result;
    }
}
