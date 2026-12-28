using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int imageWidth = 300;
        const int imageHeight = 300;
        const string outputFile = "star.png";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(imageWidth, imageHeight))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable high‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Translate the origin to the centre where we want the star
                    const float translateX = imageWidth / 2f;
                    const float translateY = imageHeight / 2f;
                    graphics.TranslateTransform(translateX, translateY);

                    // Build a 5‑pointed star centered at (0,0)
                    PointF[] starPoints = CreateStarPoints(
                        centerX: 0,
                        centerY: 0,
                        outerRadius: 100,
                        innerRadius: 40,
                        numPoints: 5);

                    using (var path = new GraphicsPath())
                    {
                        path.AddPolygon(starPoints);

                        // Fill the star with a solid gold brush
                        using (var brush = new SolidBrush(Color.Gold))
                        {
                            graphics.FillPath(brush, path);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Star image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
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
    /// <param name="numPoints">Number of star points (e.g., 5).</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY,
                                             float outerRadius, float innerRadius,
                                             int numPoints)
    {
        var points = new List<PointF>();
        double angleStep = Math.PI / numPoints; // half of the full angle between outer points

        for (int i = 0; i < 2 * numPoints; i++)
        {
            double angle = i * angleStep - Math.PI / 2; // start at the top
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            float x = centerX + (float)(radius * Math.Cos(angle));
            float y = centerY + (float)(radius * Math.Sin(angle));
            points.Add(new PointF(x, y));
        }

        return points.ToArray();
    }
}
