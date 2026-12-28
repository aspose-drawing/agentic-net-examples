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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "polygons.png");

        try
        {
            // Create a bitmap to draw on (400x400 pixels, 32bpp ARGB)
            using (var bitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // ---------- Polygon 1: Red Triangle ----------
                    PointF[] triangle = new PointF[]
                    {
                        new PointF(50, 350),
                        new PointF(200, 150),
                        new PointF(350, 350)
                    };
                    using (var brush = new SolidBrush(Color.FromArgb(180, Color.Red)))
                    using (var pen = new Pen(Color.DarkRed, 2))
                    {
                        graphics.FillPolygon(brush, triangle);
                        graphics.DrawPolygon(pen, triangle);
                    }

                    // ---------- Polygon 2: Green Quadrilateral ----------
                    PointF[] quad = new PointF[]
                    {
                        new PointF(50, 50),
                        new PointF(150, 30),
                        new PointF(250, 80),
                        new PointF(350, 20)
                    };
                    using (var brush = new SolidBrush(Color.FromArgb(150, Color.Green)))
                    using (var pen = new Pen(Color.DarkGreen, 2))
                    {
                        graphics.FillPolygon(brush, quad);
                        graphics.DrawPolygon(pen, quad);
                    }

                    // ---------- Polygon 3: Blue Star ----------
                    PointF[] star = CreateStarPoints(centerX: 200, centerY: 200, outerRadius: 100, innerRadius: 40, points: 5);
                    using (var brush = new SolidBrush(Color.FromArgb(120, Color.Blue)))
                    using (var pen = new Pen(Color.Navy, 2))
                    {
                        graphics.FillPolygon(brush, star);
                        graphics.DrawPolygon(pen, star);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created and report its size
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                Console.WriteLine($"Image successfully saved to '{outputPath}'. Size: {info.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Generates points for a regular star shape.
    /// </summary>
    /// <param name="centerX">X coordinate of the star centre.</param>
    /// <param name="centerY">Y coordinate of the star centre.</param>
    /// <param name="outerRadius">Radius of the outer vertices.</param>
    /// <param name="innerRadius">Radius of the inner vertices.</param>
    /// <param name="points">Number of star points (e.g., 5 for a classic star).</param>
    /// <returns>Array of PointF defining the star polygon.</returns>
    private static PointF[] CreateStarPoints(float centerX, float centerY, float outerRadius, float innerRadius, int points)
    {
        if (points < 2)
            throw new ArgumentException("Star must have at least 2 points.", nameof(points));

        int totalVertices = points * 2;
        PointF[] result = new PointF[totalVertices];
        double angleStep = Math.PI / points; // half step because we alternate outer/inner

        for (int i = 0; i < totalVertices; i++)
        {
            double angle = i * angleStep - Math.PI / 2; // start at top
            float radius = (i % 2 == 0) ? outerRadius : innerRadius;
            float x = centerX + (float)(radius * Math.Cos(angle));
            float y = centerY + (float)(radius * Math.Sin(angle));
            result[i] = new PointF(x, y);
        }

        return result;
    }
}
