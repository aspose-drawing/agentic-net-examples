using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputPath = "output.png";

        try
        {
            // Create a bitmap and obtain a graphics object for drawing.
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white.
                graphics.Clear(Color.White);

                // Define triangle vertices.
                Point[] polygonPoints = new Point[]
                {
                    new Point(50, 250),
                    new Point(200, 50),
                    new Point(350, 250)
                };

                // Fill the triangle with a solid light‑blue brush.
                using (var solidBrush = new SolidBrush(Color.LightBlue))
                {
                    graphics.FillPolygon(solidBrush, polygonPoints);
                }

                // Define ellipse bounding rectangle.
                Rectangle ellipseRect = new Rectangle(100, 80, 200, 140);

                // Fill the ellipse with a diagonal red‑to‑blue gradient.
                using (var gradientBrush = new LinearGradientBrush(
                    ellipseRect,
                    Color.Red,
                    Color.Blue,
                    LinearGradientMode.ForwardDiagonal))
                {
                    graphics.FillEllipse(gradientBrush, ellipseRect);
                }

                // Draw outlines for clarity.
                using (var pen = new Pen(Color.DarkGray, 2))
                {
                    graphics.DrawPolygon(pen, polygonPoints);
                    graphics.DrawEllipse(pen, ellipseRect);
                }

                // Save the image as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to \"{outputPath}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
