using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image size and output file
        const int width = 400;
        const int height = 400;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "star.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Build a 5‑point star using polar coordinates
                    PointF[] starPoints = CreateStarPoints(
                        centerX: width / 2f,
                        centerY: height / 2f,
                        outerRadius: Math.Min(width, height) * 0.4f,
                        innerRadius: Math.Min(width, height) * 0.2f,
                        numPoints: 5);

                    // Create a path that represents the star polygon
                    using (var starPath = new GraphicsPath())
                    {
                        starPath.AddPolygon(starPoints);

                        // Fill the star with a solid brush
                        using (var brush = new SolidBrush(Color.Gold))
                        {
                            graphics.FillPath(brush, starPath);
                        }

                        // Optional: draw an outline
                        using (var pen = new Pen(Color.DarkGoldenrod, 2))
                        {
                            graphics.DrawPath(pen, starPath);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Star image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the star image:");
            Console.Error.WriteLine(ex);
        }
    }

    /// <summary>
    /// Generates the points of a regular star shape.
    /// </summary>
    /// <param name="centerX">X coordinate of the star centre.</param>
    /// <param name="centerY">Y coordinate of the star centre.</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="numPoints">Number of star points (e.g., 5).</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY,
                                             float outerRadius, float innerRadius,
                                             int numPoints)
    {
        if (numPoints < 2)
            throw new ArgumentException("Star must have at least 2 points.", nameof(numPoints));

        int totalVertices = numPoints * 2;
        PointF[] points = new PointF[totalVertices];
        double angleStep = Math.PI / numPoints; // half step because we alternate outer/inner

        for (int i = 0; i < totalVertices; i++)
        {
            double angle = i * angleStep - Math.PI / 2; // start at -90° (upwards)
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                centerX + (float)(radius * Math.Cos(angle)),
                centerY + (float)(radius * Math.Sin(angle)));
        }

        return points;
    }
}
