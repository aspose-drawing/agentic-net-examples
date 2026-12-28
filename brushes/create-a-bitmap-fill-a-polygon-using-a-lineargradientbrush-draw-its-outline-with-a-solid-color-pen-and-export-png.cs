using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputFile = "gradient_polygon.png";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Define polygon points (a simple star shape)
                    PointF[] points = new PointF[]
                    {
                        new PointF(200, 50),
                        new PointF(240, 150),
                        new PointF(350, 150),
                        new PointF(260, 220),
                        new PointF(300, 330),
                        new PointF(200, 260),
                        new PointF(100, 330),
                        new PointF(140, 220),
                        new PointF(50, 150),
                        new PointF(160, 150)
                    };

                    // Create a linear gradient brush that spans the whole image
                    RectangleF gradientRect = new RectangleF(0, 0, width, height);
                    using (var gradientBrush = new LinearGradientBrush(
                               gradientRect,
                               Color.Red,
                               Color.Blue,
                               45f))
                    {
                        // Fill the polygon with the gradient
                        graphics.FillPolygon(gradientBrush, points);
                    }

                    // Draw the polygon outline with a solid pen
                    using (var outlinePen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPolygon(outlinePen, points);
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to \"{outputFile}\".");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
