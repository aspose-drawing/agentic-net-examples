using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputFile = Path.Combine(Environment.CurrentDirectory, "hexagon.png");

        try
        {
            const int width = 400;
            const int height = 400;
            const float radius = 150f;
            float centerX = width / 2f;
            float centerY = height / 2f;

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable anti-aliasing for smoother edges
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Build the six points of a regular hexagon
                    PointF[] hexagonPoints = new PointF[6];
                    for (int i = 0; i < 6; i++)
                    {
                        // Start at the top (‑90°) and step 60° each vertex
                        double angle = Math.PI / 3 * i - Math.PI / 2;
                        float x = centerX + radius * (float)Math.Cos(angle);
                        float y = centerY + radius * (float)Math.Sin(angle);
                        hexagonPoints[i] = new PointF(x, y);
                    }

                    // Fill the hexagon with a solid brush
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        graphics.FillPolygon(brush, hexagonPoints);
                    }

                    // Optionally draw the outline of the hexagon
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPolygon(pen, hexagonPoints);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Hexagon image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine("An error occurred while creating the hexagon image:");
            Console.Error.WriteLine(ex);
        }
    }
}
