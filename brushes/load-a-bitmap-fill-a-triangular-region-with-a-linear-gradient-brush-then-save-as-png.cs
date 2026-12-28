using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare output folder
        string outputFolder = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputFolder);

        // Step 1: Create a simple source bitmap and save it (this acts as the "loadable" image)
        string sourcePath = Path.Combine(outputFolder, "source.png");
        using (Bitmap sourceBitmap = new Bitmap(200, 200))
        {
            using (Graphics g = Graphics.FromImage(sourceBitmap))
            {
                g.Clear(Color.White);
            }
            sourceBitmap.Save(sourcePath, ImageFormat.Png);
        }

        // Step 2: Load the bitmap, draw a triangle filled with a linear gradient, and save as PNG
        string resultPath = Path.Combine(outputFolder, "triangle.png");
        using (Bitmap bitmap = new Bitmap(sourcePath))
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Define the three points of the triangle
                PointF[] trianglePoints = new PointF[]
                {
                    new PointF(50f, 150f),   // Bottom‑left
                    new PointF(150f, 150f),  // Bottom‑right
                    new PointF(100f, 50f)    // Top‑center
                };

                // Create a linear gradient brush that spans the triangle's bounding rectangle
                RectangleF brushRect = new RectangleF(50f, 50f, 100f, 100f);
                using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                           brushRect,
                           Color.Blue,
                           Color.Red,
                           LinearGradientMode.ForwardDiagonal))
                {
                    graphics.FillPolygon(gradientBrush, trianglePoints);
                }
            }

            // Save the modified bitmap as PNG
            bitmap.Save(resultPath, ImageFormat.Png);
        }

        Console.WriteLine($"Triangle image saved successfully to: {resultPath}");
    }
}
