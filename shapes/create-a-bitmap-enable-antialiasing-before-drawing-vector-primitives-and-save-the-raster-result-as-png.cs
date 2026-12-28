using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            const int width = 400;
            const int height = 300;

            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable anti‑aliasing for smoother vector output.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Fill the background with white.
                    using (var backgroundBrush = new SolidBrush(Color.White))
                    {
                        graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                    }

                    // Draw a red ellipse.
                    using (var redPen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawEllipse(redPen, 50, 50, 300, 200);
                    }

                    // Draw a blue rectangle.
                    using (var bluePen = new Pen(Color.Blue, 2))
                    {
                        graphics.DrawRectangle(bluePen, 100, 80, 200, 120);
                    }

                    // Draw a green diagonal line.
                    using (var greenPen = new Pen(Color.Green, 4))
                    {
                        graphics.DrawLine(greenPen, 0, 0, width, height);
                    }

                    // Draw a polygon filled with a linear gradient.
                    Point[] polygonPoints =
                    {
                        new Point(200, 20),
                        new Point(350, 150),
                        new Point(250, 250),
                        new Point(150, 200)
                    };

                    using (var gradientBrush = new LinearGradientBrush(
                               new Rectangle(150, 20, 200, 230),
                               Color.Yellow,
                               Color.Orange,
                               LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillPolygon(gradientBrush, polygonPoints);
                    }

                    // Save the result as PNG in the current directory.
                    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");
                    bitmap.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Image successfully saved to: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report the error and rethrow.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
