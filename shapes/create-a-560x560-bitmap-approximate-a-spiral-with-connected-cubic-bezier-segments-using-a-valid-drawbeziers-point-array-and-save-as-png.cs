using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 560;
        const int height = 560;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "spiral.png");

        try
        {
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Fill background
                graphics.Clear(Color.White);

                // Build points for a spiral approximated by cubic Bezier segments
                PointF[] spiralPoints = BuildSpiralPoints(width, height, segmentCount: 8);

                // Draw the spiral
                graphics.DrawBeziers(Pens.Blue, spiralPoints);

                // Save as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"Spiral image saved to '{outputPath}' ({info.Length} bytes).");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    /// <summary>
    /// Generates an array of points suitable for Graphics.DrawBeziers that approximates a spiral.
    /// The array length is 3 * segmentCount + 1 (multiple of 3 plus 1).
    /// </summary>
    static PointF[] BuildSpiralPoints(int canvasWidth, int canvasHeight, int segmentCount)
    {
        float centerX = canvasWidth / 2f;
        float centerY = canvasHeight / 2f;

        // Spiral parameters
        float maxRadius = Math.Min(canvasWidth, canvasHeight) * 0.45f; // leave a margin
        float radiusStep = maxRadius / segmentCount;
        float angleStep = (float)(Math.PI * 2 / segmentCount); // one full turn per segment

        var points = new List<PointF>();

        // Starting point at the centre of the canvas
        points.Add(new PointF(centerX, centerY));

        for (int i = 0; i < segmentCount; i++)
        {
            float startAngle = i * angleStep;
            float endAngle = (i + 1) * angleStep;
            float startRadius = i * radiusStep;
            float endRadius = (i + 1) * radiusStep;

            // Control points placed at 1/3 and 2/3 of the way along the segment
            float ctrl1Angle = startAngle + angleStep / 3f;
            float ctrl2Angle = startAngle + 2f * angleStep / 3f;
            float ctrl1Radius = startRadius + radiusStep / 3f;
            float ctrl2Radius = startRadius + 2f * radiusStep / 3f;

            PointF ctrl1 = PolarToCartesian(centerX, centerY, ctrl1Radius, ctrl1Angle);
            PointF ctrl2 = PolarToCartesian(centerX, centerY, ctrl2Radius, ctrl2Angle);
            PointF end   = PolarToCartesian(centerX, centerY, endRadius, endAngle);

            points.Add(ctrl1);
            points.Add(ctrl2);
            points.Add(end);
        }

        return points.ToArray();
    }

    /// <summary>
    /// Converts polar coordinates (radius, angle) to Cartesian coordinates.
    /// Angle is in radians; 0 points to the right (positive X) and increases clockwise.
    /// </summary>
    static PointF PolarToCartesian(float cx, float cy, float radius, float angle)
    {
        float x = cx + radius * (float)Math.Cos(angle);
        float y = cy + radius * (float)Math.Sin(angle);
        return new PointF(x, y);
    }
}
