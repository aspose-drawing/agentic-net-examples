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
        const int height = 400;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Build a complex shape using a GraphicsPath
                    using (var path = new GraphicsPath())
                    {
                        // 1. Large rectangle
                        path.AddRectangle(new Rectangle(50, 50, 300, 300));

                        // 2. Ellipse that will be cut out later
                        var ellipseRect = new RectangleF(150, 150, 100, 100);
                        path.AddEllipse(ellipseRect);

                        // 3. Triangle (polygon) overlapping the rectangle
                        var triangle = new PointF[]
                        {
                            new PointF(200, 70),
                            new PointF(250, 200),
                            new PointF(150, 200)
                        };
                        path.AddPolygon(triangle);

                        // Create a region from the path
                        using (var region = new Region(path))
                        {
                            // Exclude the ellipse area to make a hole
                            region.Exclude(ellipseRect);

                            // Fill the resulting complex region with a solid brush
                            using (var brush = new SolidBrush(Color.CornflowerBlue))
                            {
                                graphics.FillRegion(brush, region);
                            }
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
