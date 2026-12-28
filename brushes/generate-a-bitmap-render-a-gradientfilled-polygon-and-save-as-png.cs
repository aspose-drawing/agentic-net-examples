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
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gradient_polygon.png");

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Define the vertices of the polygon
                    PointF[] polygonPoints = new PointF[]
                    {
                        new PointF(50, 250),
                        new PointF(200, 50),
                        new PointF(350, 250)
                    };

                    // Determine a rectangle that bounds the polygon for the gradient brush
                    var bounds = new RectangleF(50, 50, 300, 200);

                    // Create a linear gradient brush (blue to red, diagonal)
                    using (var gradientBrush = new LinearGradientBrush(
                        bounds,
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the polygon with the gradient
                        graphics.FillPolygon(gradientBrush, polygonPoints);
                    }

                    // Optionally draw the polygon outline
                    using (var outlinePen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPolygon(outlinePen, polygonPoints);
                    }
                }

                // Save the bitmap as a PNG file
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
