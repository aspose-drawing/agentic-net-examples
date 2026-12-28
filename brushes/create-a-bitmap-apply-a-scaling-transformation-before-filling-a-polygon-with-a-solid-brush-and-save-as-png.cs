using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "scaled_polygon.png");

        // Create a bitmap to draw on
        using (Bitmap bitmap = new Bitmap(200, 200))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear the canvas with a white background
                graphics.Clear(Color.White);

                // Apply a scaling transformation (150% in both X and Y)
                graphics.ScaleTransform(1.5f, 1.5f, MatrixOrder.Prepend);

                // Define a simple triangle polygon (coordinates before scaling)
                PointF[] polygonPoints = new PointF[]
                {
                    new PointF(20f, 20f),
                    new PointF(180f, 20f),
                    new PointF(100f, 180f)
                };

                // Create a solid brush with a distinct color
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 0, 120, 215)))
                {
                    // Fill the polygon using the transformed graphics context
                    graphics.FillPolygon(brush, polygonPoints);
                }
            }

            // Save the resulting image as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
