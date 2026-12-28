using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputFile = Path.Combine(Environment.CurrentDirectory, "clipped_star.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(400, 400))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Build a complex clipping path – a 5‑point star
                    using (var starPath = new GraphicsPath())
                    {
                        Point[] starPoints = CreateStarPoints(5, 180, 80, new Point(200, 200));
                        starPath.AddPolygon(starPoints);
                        starPath.CloseFigure();

                        // Apply the clipping path
                        graphics.SetClip(starPath, CombineMode.Replace);

                        // Fill the clipped region with a gradient brush
                        using (var brush = new LinearGradientBrush(
                                   new Point(0, 0),
                                   new Point(400, 400),
                                   Color.FromArgb(255, 0, 120, 215),   // start color
                                   Color.FromArgb(255, 232, 17, 35))) // end color
                        {
                            graphics.FillRectangle(brush, 0, 0, 400, 400);
                        }

                        // Optional: draw the outline of the star for visual reference
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen, starPath);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputFile))
            {
                Console.WriteLine($"Image successfully saved to: {outputFile}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Generates points for a regular star shape.
    /// </summary>
    /// <param name="numPoints">Number of star points (e.g., 5).</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="center">Center point of the star.</param>
    /// <returns>Array of Point structures defining the star polygon.</returns>
    private static Point[] CreateStarPoints(int numPoints, int outerRadius, int innerRadius, Point center)
    {
        if (numPoints < 2)
            throw new ArgumentException("Star must have at least 2 points.", nameof(numPoints));

        int totalVertices = numPoints * 2;
        Point[] points = new Point[totalVertices];
        double angleStep = Math.PI / numPoints; // half step because we alternate outer/inner

        for (int i = 0; i < totalVertices; i++)
        {
            double radius = (i % 2 == 0) ? outerRadius : innerRadius;
            double angle = i * angleStep - Math.PI / 2; // start at top

            int x = (int)Math.Round(center.X + radius * Math.Cos(angle));
            int y = (int)Math.Round(center.Y + radius * Math.Sin(angle));
            points[i] = new Point(x, y);
        }

        return points;
    }
}
