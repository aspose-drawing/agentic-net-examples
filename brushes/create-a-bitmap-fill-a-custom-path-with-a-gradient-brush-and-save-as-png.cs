using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file name in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "customPathGradient.png");

        // Create a bitmap to draw on
        using (var bitmap = new Bitmap(400, 300))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Define a custom shape using GraphicsPath (a simple star)
                using (var path = new GraphicsPath())
                {
                    // Star points
                    PointF[] points = new PointF[]
                    {
                        new PointF(200, 30),
                        new PointF(240, 150),
                        new PointF(360, 150),
                        new PointF(260, 210),
                        new PointF(300, 330),
                        new PointF(200, 260),
                        new PointF(100, 330),
                        new PointF(140, 210),
                        new PointF(40, 150),
                        new PointF(160, 150)
                    };
                    path.AddPolygon(points);

                    // Create a linear gradient brush that spans the bounding rectangle of the path
                    RectangleF bounds = path.GetBounds();
                    using (var gradientBrush = new LinearGradientBrush(
                        bounds,
                        Color.FromArgb(255, 255, 0, 0),   // Red at start
                        Color.FromArgb(255, 0, 0, 255),   // Blue at end
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the custom path with the gradient
                        graphics.FillPath(gradientBrush, path);
                    }

                    // Optionally draw the outline of the path
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPath(pen, path);
                    }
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
            // If saving failed, raise an exception to avoid silent success
            throw new InvalidOperationException($"Failed to create the output file at '{outputPath}'.");
        }
    }
}
