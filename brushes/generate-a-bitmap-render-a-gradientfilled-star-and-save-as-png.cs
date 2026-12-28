using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 400;
        const int outerRadius = 150;
        const int innerRadius = 60;
        const int starPoints = 5;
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

                    // Build the star shape using a GraphicsPath
                    using (var starPath = new GraphicsPath())
                    {
                        PointF[] points = CreateStarPoints(
                            centerX: width / 2f,
                            centerY: height / 2f,
                            outerRadius,
                            innerRadius,
                            starPoints);

                        starPath.AddPolygon(points);

                        // Create a gradient brush that fills the star
                        using (var gradientBrush = new PathGradientBrush(starPath))
                        {
                            gradientBrush.CenterColor = Color.Yellow;
                            gradientBrush.SurroundColors = new[] { Color.Red };
                            gradientBrush.CenterPoint = new PointF(width / 2f, height / 2f);

                            // Fill the star with the gradient
                            graphics.FillPath(gradientBrush, starPath);
                        }

                        // Optional: draw a thin outline around the star
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(outlinePen, starPath);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputFile))
            {
                Console.WriteLine($"Star image successfully saved to '{Path.GetFullPath(outputFile)}'.");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    /// <summary>
    /// Generates the points of a regular star polygon.
    /// </summary>
    /// <param name="centerX">X coordinate of the star centre.</param>
    /// <param name="centerY">Y coordinate of the star centre.</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="numPoints">Number of star points (e.g., 5 for a classic star).</param>
    /// <returns>Array of points defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius, int numPoints)
    {
        int totalVertices = numPoints * 2;
        PointF[] pts = new PointF[totalVertices];
        double angleStep = Math.PI / numPoints; // 180° / numPoints in radians

        for (int i = 0; i < totalVertices; i++)
        {
            double radius = (i % 2 == 0) ? outerRadius : innerRadius;
            double angle = i * angleStep - Math.PI / 2; // start at -90° so the star points up
            float x = centerX + (float)(radius * Math.Cos(angle));
            float y = centerY + (float)(radius * Math.Sin(angle));
            pts[i] = new PointF(x, y);
        }

        return pts;
    }
}
