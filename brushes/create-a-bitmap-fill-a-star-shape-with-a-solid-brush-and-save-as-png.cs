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
            const int width = 400;
            const int height = 400;

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Calculate points for a 5‑pointed star
                    var starPoints = new PointF[10];
                    double centerX = width / 2.0;
                    double centerY = height / 2.0;
                    double outerRadius = Math.Min(width, height) * 0.4;
                    double innerRadius = outerRadius * 0.5;

                    for (int i = 0; i < 10; i++)
                    {
                        // Angle starts at -90° (pointing up) and steps 36° (π/5 rad)
                        double angle = -Math.PI / 2 + i * Math.PI / 5;
                        double radius = (i % 2 == 0) ? outerRadius : innerRadius;

                        float x = (float)(centerX + radius * Math.Cos(angle));
                        float y = (float)(centerY + radius * Math.Sin(angle)); // Y grows downwards in GDI+

                        starPoints[i] = new PointF(x, y);
                    }

                    // Fill the star with a solid brush
                    using (var brush = new SolidBrush(Color.Gold))
                    {
                        graphics.FillPolygon(brush, starPoints);
                    }
                }

                // Determine output path (relative to the executable directory)
                string outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "star.png");

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Star image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred while creating the star image: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
