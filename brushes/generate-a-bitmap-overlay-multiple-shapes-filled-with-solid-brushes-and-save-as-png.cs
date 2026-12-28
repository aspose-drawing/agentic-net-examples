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
            // Output file path
            string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "shapes.png");

            const int width = 400;
            const int height = 300;

            // Create a 32‑bit ARGB bitmap
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Draw a solid red rectangle
                    using (var redBrush = new SolidBrush(Color.FromArgb(255, 255, 0, 0)))
                    {
                        var rect = new Rectangle(50, 50, 100, 80);
                        graphics.FillRectangle(redBrush, rect);
                    }

                    // Draw a solid green ellipse
                    using (var greenBrush = new SolidBrush(Color.FromArgb(255, 0, 255, 0)))
                    {
                        graphics.FillEllipse(greenBrush, 200f, 50f, 120f, 80f);
                    }

                    // Draw a solid blue triangle
                    using (var blueBrush = new SolidBrush(Color.FromArgb(255, 0, 0, 255)))
                    {
                        Point[] triangle =
                        {
                            new Point(150, 200),
                            new Point(250, 200),
                            new Point(200, 120)
                        };
                        graphics.FillPolygon(blueBrush, triangle);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
        }
    }
}
