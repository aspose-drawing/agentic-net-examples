using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names (relative to the current directory)
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.png");
        string resultPath = Path.Combine(Environment.CurrentDirectory, "result.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it to disk.
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with a light gray color
                    using (var bgBrush = new SolidBrush(Color.LightGray))
                    {
                        g.FillRectangle(bgBrush, new RectangleF(0, 0, sourceBitmap.Width, sourceBitmap.Height));
                    }
                }

                // Save the source bitmap as PNG
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 2: Load the bitmap we just created.
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(sourcePath))
            {
                // ------------------------------------------------------------
                // Step 3: Prepare a custom path (a five‑pointed star).
                // ------------------------------------------------------------
                using (var starPath = new GraphicsPath())
                {
                    PointF[] starPoints = CreateStarPoints(
                        centerX: bitmap.Width / 2f,
                        centerY: bitmap.Height / 2f,
                        outerRadius: 80f,
                        innerRadius: 35f,
                        points: 5);
                    starPath.AddPolygon(starPoints);

                    // ------------------------------------------------------------
                    // Step 4: Create a linear gradient brush that spans the bitmap.
                    // ------------------------------------------------------------
                    using (var gradientBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        Color.FromArgb(255, 255, 0, 0),   // Red
                        Color.FromArgb(255, 0, 0, 255),   // Blue
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // ------------------------------------------------------------
                        // Step 5: Fill the custom path with the gradient brush.
                        // ------------------------------------------------------------
                        using (var g = Graphics.FromImage(bitmap))
                        {
                            g.SmoothingMode = SmoothingMode.AntiAlias;
                            g.FillPath(gradientBrush, starPath);

                            // Optional: draw the outline of the star
                            using (var outlinePen = new Pen(Color.Black, 2))
                            {
                                g.DrawPath(outlinePen, starPath);
                            }
                        }
                    }
                }

                // ------------------------------------------------------------
                // Step 6: Save the modified bitmap as PNG.
                // ------------------------------------------------------------
                bitmap.Save(resultPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 7: Verify that the result file exists and report success.
            // ------------------------------------------------------------
            if (File.Exists(resultPath) && new FileInfo(resultPath).Length > 0)
            {
                Console.WriteLine($"Image successfully created: {resultPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the result image.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any errors and exit with failure.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Generates points for a regular star shape.
    /// </summary>
    private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius, int points)
    {
        if (points < 2) throw new ArgumentException("Star must have at least 2 points.", nameof(points));

        var result = new PointF[points * 2];
        double angleStep = Math.PI / points;
        double angle = -Math.PI / 2; // start at the top

        for (int i = 0; i < points * 2; i++)
        {
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            float x = centerX + (float)(radius * Math.Cos(angle));
            float y = centerY + (float)(radius * Math.Sin(angle));
            result[i] = new PointF(x, y);
            angle += angleStep;
        }

        return result;
    }
}
