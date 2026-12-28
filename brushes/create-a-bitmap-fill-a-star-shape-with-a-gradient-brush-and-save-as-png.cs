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
                    // Clear background
                    graphics.Clear(Color.White);

                    // Define star points (5‑pointed star)
                    PointF[] starPoints = CreateStarPoints(
                        centerX: width / 2f,
                        centerY: height / 2f,
                        outerRadius: Math.Min(width, height) * 0.4f,
                        innerRadius: Math.Min(width, height) * 0.2f,
                        numPoints: 5);

                    // Build a path for the star shape
                    using (var starPath = new GraphicsPath())
                    {
                        starPath.AddPolygon(starPoints);

                        // Create a linear gradient brush that spans the bitmap
                        using (var gradientBrush = new LinearGradientBrush(
                            new PointF(0, 0),
                            new PointF(width, height),
                            Color.Gold,
                            Color.OrangeRed))
                        {
                            // Fill the star shape with the gradient
                            graphics.FillPath(gradientBrush, starPath);
                        }

                        // Optionally draw the outline of the star
                        using (var pen = new Pen(Color.DarkBlue, 2))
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
            Console.Error.WriteLine($"An error occurred while creating the star image: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Generates points for a regular star polygon.
    /// </summary>
    /// <param name="centerX">X coordinate of the star centre.</param>
    /// <param name="centerY">Y coordinate of the star centre.</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="numPoints">Number of star points (e.g., 5).</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius, int numPoints)
    {
        if (numPoints < 2)
            throw new ArgumentException("Star must have at least 2 points.", nameof(numPoints));

        int totalVertices = numPoints * 2;
        PointF[] points = new PointF[totalVertices];
        double angleStep = Math.PI / numPoints; // half step because we alternate outer/inner

        for (int i = 0; i < totalVertices; i++)
        {
            double angle = i * angleStep - Math.PI / 2; // start at -90° (pointing up)
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                centerX + (float)(radius * Math.Cos(angle)),
                centerY + (float)(radius * Math.Sin(angle)));
        }

        return points;
    }
}
