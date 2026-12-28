using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 300;
        const string outputPath = "polygon.png";

        // Create a 300x300 bitmap
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white for visibility
                graphics.Clear(Color.White);

                // Define the vertices of the polygon
                Point[] points = new Point[]
                {
                    new Point(150, 30),   // Top vertex
                    new Point(270, 250),  // Bottom right
                    new Point(30, 250)    // Bottom left
                };

                // Build a GraphicsPath containing the polygon
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(points);

                    // Create a yellow pen with a reasonable width
                    using (var pen = new Pen(Color.Yellow, 3))
                    {
                        // Draw the polygon via the path
                        graphics.DrawPath(pen, path);
                    }
                }
            }

            // Save the bitmap as a PNG file
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Polygon image successfully saved to '{outputPath}'.");
    }
}
