using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "filled_ellipse.png");

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear the background to white.
                    graphics.Clear(Color.White);

                    // Define a solid brush with a custom color.
                    using (var brush = new SolidBrush(Color.FromArgb(255, 0, 128, 255))) // Azure-like color
                    {
                        // Define the bounding rectangle for the ellipse.
                        var ellipseRect = new RectangleF(50, 30, width - 100, height - 60);

                        // Fill the ellipse with the solid brush.
                        graphics.FillEllipse(brush, ellipseRect);
                    }

                    // Optional: draw an outline around the ellipse.
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        var ellipseRect = new RectangleF(50, 30, width - 100, height - 60);
                        graphics.DrawEllipse(pen, ellipseRect);
                    }

                    // Save the resulting image as PNG.
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
