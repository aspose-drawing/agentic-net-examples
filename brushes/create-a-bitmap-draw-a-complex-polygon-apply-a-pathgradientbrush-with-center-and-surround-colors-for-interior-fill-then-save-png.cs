using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image size
        const int width = 800;
        const int height = 600;

        // Output file (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gradient_polygon.png");

        try
        {
            // Create a bitmap with 32‑bpp ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background
                graphics.Clear(Color.White);

                // Define points of a complex polygon (a star shape)
                PointF[] points = new PointF[]
                {
                    new PointF(400, 100),
                    new PointF(470, 300),
                    new PointF(680, 300),
                    new PointF(510, 430),
                    new PointF(580, 640),
                    new PointF(400, 520),
                    new PointF(220, 640),
                    new PointF(290, 430),
                    new PointF(120, 300),
                    new PointF(330, 300)
                };

                // Build a GraphicsPath from the points
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(points);

                    // Create a PathGradientBrush that fills the interior of the polygon
                    using (var brush = new PathGradientBrush(points))
                    {
                        // Center color (bright)
                        brush.CenterColor = Color.Yellow;

                        // Surround colors (different for each vertex)
                        brush.SurroundColors = new Color[]
                        {
                            Color.Red,
                            Color.Orange,
                            Color.Green,
                            Color.Cyan,
                            Color.Blue,
                            Color.Purple,
                            Color.Magenta,
                            Color.Lime,
                            Color.Brown,
                            Color.Gray
                        };

                        // Optional: adjust the focus scales for a smoother transition
                        brush.FocusScales = new PointF(0.8f, 0.8f);

                        // Fill the polygon with the gradient brush
                        graphics.FillPath(brush, path);
                    }

                    // Draw the polygon outline
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
