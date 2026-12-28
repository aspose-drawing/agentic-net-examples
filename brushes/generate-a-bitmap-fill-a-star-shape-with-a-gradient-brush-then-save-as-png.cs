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
            // Define output file path (relative to the current directory)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "star.png");

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(400, 400))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Parameters for the star shape
                    float centerX = 200f;
                    float centerY = 200f;
                    float outerRadius = 150f;
                    float innerRadius = 60f;

                    // Compute the 10 points of a 5‑pointed star
                    PointF[] starPoints = new PointF[10];
                    for (int i = 0; i < 10; i++)
                    {
                        double angle = Math.PI / 5 * i - Math.PI / 2; // start at -90°
                        float radius = (i % 2 == 0) ? outerRadius : innerRadius;
                        starPoints[i] = new PointF(
                            centerX + (float)(radius * Math.Cos(angle)),
                            centerY + (float)(radius * Math.Sin(angle))
                        );
                    }

                    // Build a path from the star points
                    using (var starPath = new GraphicsPath())
                    {
                        starPath.AddPolygon(starPoints);

                        // Determine the bounding rectangle for the gradient brush
                        RectangleF bounds = starPath.GetBounds();

                        // Create a linear gradient brush (gold to orange‑red)
                        using (var gradientBrush = new LinearGradientBrush(
                            bounds,
                            Color.Gold,
                            Color.OrangeRed,
                            LinearGradientMode.ForwardDiagonal))
                        {
                            // Fill the star shape with the gradient
                            graphics.FillPath(gradientBrush, starPath);
                        }

                        // Optional: draw an outline around the star
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(outlinePen, starPath);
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
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
