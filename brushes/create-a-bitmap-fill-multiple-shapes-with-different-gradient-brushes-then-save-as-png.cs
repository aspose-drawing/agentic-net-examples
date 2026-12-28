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
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gradient_shapes.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // 1. Rectangle with a horizontal blue gradient
                    var rect = new Rectangle(0, 0, width / 2, height / 2);
                    using (var rectBrush = new LinearGradientBrush(
                        rect,
                        Color.Blue,
                        Color.LightBlue,
                        LinearGradientMode.Horizontal))
                    {
                        graphics.FillRectangle(rectBrush, rect);
                    }

                    // 2. Ellipse with a vertical red gradient
                    var ellipseRect = new Rectangle(width / 2, 0, width / 2, height / 2);
                    using (var ellipseBrush = new LinearGradientBrush(
                        ellipseRect,
                        Color.Red,
                        Color.Pink,
                        LinearGradientMode.Vertical))
                    {
                        graphics.FillEllipse(ellipseBrush, ellipseRect);
                    }

                    // 3. Polygon with a diagonal green‑to‑yellow gradient
                    Point[] polygonPoints =
                    {
                        new Point(width / 4, height / 2 + 20),
                        new Point(width / 2, height - 20),
                        new Point(3 * width / 4, height / 2 + 20)
                    };
                    var polyRect = new Rectangle(0, height / 2, width, height / 2);
                    using (var polyBrush = new LinearGradientBrush(
                        polyRect,
                        Color.Green,
                        Color.Yellow,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillPolygon(polyBrush, polygonPoints);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
