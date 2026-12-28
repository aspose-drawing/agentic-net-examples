using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Paths for the temporary base image and the final result
            string baseImagePath = Path.Combine(outputDir, "base.png");
            string resultImagePath = Path.Combine(outputDir, "result.png");

            // -----------------------------------------------------------------
            // 1. Create a simple base PNG image (400x400, light gray background)
            // -----------------------------------------------------------------
            using (var baseBitmap = new Bitmap(400, 400))
            {
                using (var g = Graphics.FromImage(baseBitmap))
                {
                    g.Clear(Color.LightGray);
                }

                // Save the base image to disk
                baseBitmap.Save(baseImagePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // 2. Load the base image, draw a star with a gradient fill, and save
            // -----------------------------------------------------------------
            using (var image = (Bitmap)Image.FromFile(baseImagePath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Enable high‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Create a 5‑pointed star centered in the image
                    PointF[] starPoints = CreateStarPoints(
                        numPoints: 5,
                        outerRadius: 150f,
                        innerRadius: 60f,
                        center: new PointF(image.Width / 2f, image.Height / 2f));

                    using (var starPath = new GraphicsPath())
                    {
                        starPath.AddPolygon(starPoints);

                        // Gradient brush that spans the star's bounding rectangle
                        RectangleF bounds = starPath.GetBounds();
                        using (var gradientBrush = new LinearGradientBrush(
                                   bounds,
                                   Color.Yellow,
                                   Color.OrangeRed,
                                   LinearGradientMode.ForwardDiagonal))
                        {
                            graphics.FillPath(gradientBrush, starPath);
                        }
                    }
                }

                // Save the modified image as PNG
                image.Save(resultImagePath, ImageFormat.Png);
            }

            Console.WriteLine($"Star overlay completed. Result saved to: {resultImagePath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Generates the points of a regular star shape.
    /// </summary>
    /// <param name="numPoints">Number of star points (e.g., 5 for a classic star).</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="center">Center point of the star.</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(int numPoints, float outerRadius, float innerRadius, PointF center)
    {
        int totalVertices = numPoints * 2;
        PointF[] points = new PointF[totalVertices];
        double angleStep = Math.PI / numPoints; // 180° / numPoints in radians
        double angle = -Math.PI / 2; // Start at the top

        for (int i = 0; i < totalVertices; i++)
        {
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            points[i] = new PointF(
                center.X + (float)(radius * Math.Cos(angle)),
                center.Y + (float)(radius * Math.Sin(angle)));
            angle += angleStep;
        }

        return points;
    }
}
