using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "pentagon.png");

        // Create a 400x400 bitmap and draw a filled pentagon
        using (var bitmap = new Bitmap(400, 400))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: clear background
                graphics.Clear(Color.White);

                // Calculate pentagon vertices (centered, radius 150)
                const int vertexCount = 5;
                PointF[] points = new PointF[vertexCount];
                double startAngle = -Math.PI / 2; // start at the top
                double step = 2 * Math.PI / vertexCount;
                float radius = 150f;
                float centerX = 200f;
                float centerY = 200f;

                for (int i = 0; i < vertexCount; i++)
                {
                    double angle = startAngle + i * step;
                    points[i] = new PointF(
                        centerX + (float)(radius * Math.Cos(angle)),
                        centerY + (float)(radius * Math.Sin(angle))
                    );
                }

                // Build the path for the pentagon
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(points);

                    // Fill the pentagon with a solid brush
                    using (var brush = new SolidBrush(Color.FromArgb(255, 0, 128, 255))) // a blue shade
                    {
                        graphics.FillPath(brush, path);
                    }
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created
        if (File.Exists(outputPath))
        {
            Console.WriteLine($"Pentagon image saved successfully to '{outputPath}'.");
        }
        else
        {
            Console.Error.WriteLine("Failed to save the pentagon image.");
            Environment.Exit(1);
        }
    }
}
