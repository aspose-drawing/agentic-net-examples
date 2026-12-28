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
        const int width = 400;
        const int height = 300;

        // Output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "closed_curve.png");

        // Create a bitmap with 32bpp ARGB pixel format
        using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
        {
            // Obtain a Graphics object for drawing
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Optional: clear background
                graphics.Clear(Color.White);

                // Define points for a closed curve (a simple wave shape)
                PointF[] points = new PointF[]
                {
                    new PointF(50, 150),
                    new PointF(100, 50),
                    new PointF(150, 150),
                    new PointF(200, 50),
                    new PointF(250, 150),
                    new PointF(300, 50),
                    new PointF(350, 150)
                };

                // Create a GraphicsPath and add a closed curve
                using (GraphicsPath path = new GraphicsPath())
                {
                    // AddClosedCurve creates a smooth closed spline through the points
                    path.AddClosedCurve(points);

                    // Build a Region from the path
                    using (Region region = new Region(path))
                    {
                        // Fill the region with a solid brush
                        using (SolidBrush fillBrush = new SolidBrush(Color.LightBlue))
                        {
                            graphics.FillRegion(fillBrush, region);
                        }

                        // Draw the outline of the path
                        using (Pen outlinePen = new Pen(Color.DarkBlue, 2))
                        {
                            graphics.DrawPath(outlinePen, path);
                        }
                    }
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
