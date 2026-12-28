using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "source.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "star_filled.png");

        const int width = 400;
        const int height = 400;

        try
        {
            // -------------------------------------------------
            // 1. Create a simple source bitmap (white background)
            // -------------------------------------------------
            using (var sourceBitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the source bitmap as BMP so we can load it later
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -------------------------------------------------
            // 2. Load the bitmap from the file we just created
            // -------------------------------------------------
            using (var bitmap = new Bitmap(sourcePath))
            {
                // -------------------------------------------------
                // 3. Prepare graphics object for drawing
                // -------------------------------------------------
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // -------------------------------------------------
                    // 4. Build a 5‑point star shape
                    // -------------------------------------------------
                    PointF[] starPoints = CreateStarPoints(
                        centerX: width / 2f,
                        centerY: height / 2f,
                        outerRadius: Math.Min(width, height) * 0.4f,
                        innerRadius: Math.Min(width, height) * 0.2f,
                        numPoints: 5);

                    using (var starPath = new GraphicsPath())
                    {
                        starPath.AddPolygon(starPoints);

                        // -------------------------------------------------
                        // 5. Create a linear gradient brush (yellow → red)
                        // -------------------------------------------------
                        using (var gradientBrush = new LinearGradientBrush(
                            new RectangleF(0, 0, width, height),
                            Color.Yellow,
                            Color.Red,
                            LinearGradientMode.ForwardDiagonal))
                        {
                            // -------------------------------------------------
                            // 6. Fill the star shape with the gradient
                            // -------------------------------------------------
                            graphics.FillPath(gradientBrush, starPath);
                        }
                    }
                }

                // -------------------------------------------------
                // 7. Save the result as PNG
                // -------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Star image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while processing the image:");
            Console.Error.WriteLine(ex);
        }
        finally
        {
            // Clean up the temporary source file if it exists
            try
            {
                if (File.Exists(sourcePath))
                {
                    File.Delete(sourcePath);
                }
            }
            catch
            {
                // Ignored – not critical for the demo
            }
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
    /// <returns>Array of points defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius, int numPoints)
    {
        if (numPoints < 2) throw new ArgumentException("Star must have at least 2 points.", nameof(numPoints));

        int totalVertices = numPoints * 2;
        PointF[] points = new PointF[totalVertices];
        double angleStep = Math.PI / numPoints; // half of the full angle between outer points

        for (int i = 0; i < totalVertices; i++)
        {
            double angle = i * angleStep - Math.PI / 2; // start at the top
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                centerX + (float)(radius * Math.Cos(angle)),
                centerY + (float)(radius * Math.Sin(angle)));
        }

        return points;
    }
}
