using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;

        // Create a bitmap that will hold the drawing
        using (Bitmap bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Define the triangle vertices
                PointF[] trianglePoints = new PointF[]
                {
                    new PointF(10, height - 10),               // Bottom‑left
                    new PointF(width / 2f, 10),                // Top‑center
                    new PointF(width - 10, height - 10)        // Bottom‑right
                };

                // Create a linear gradient brush that spans the whole bitmap
                RectangleF brushBounds = new RectangleF(0, 0, width, height);
                using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                           brushBounds,
                           Color.FromArgb(255, 255, 0, 0),   // Red
                           Color.FromArgb(255, 0, 0, 255),   // Blue
                           LinearGradientMode.ForwardDiagonal))
                {
                    // Fill the triangle with the gradient
                    graphics.FillPolygon(gradientBrush, trianglePoints);
                }
            }

            // Determine output path (relative to the current directory)
            string outputPath = Path.Combine(Environment.CurrentDirectory, "triangle.png");

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);

            Console.WriteLine($"Triangle image saved successfully to: {outputPath}");
        }
    }
}
