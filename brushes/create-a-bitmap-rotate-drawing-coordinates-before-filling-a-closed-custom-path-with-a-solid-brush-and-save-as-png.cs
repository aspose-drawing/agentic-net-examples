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
        const string outputPath = "rotated_path.png";

        try
        {
            // Create a blank bitmap and obtain a graphics object for drawing
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white
                graphics.Clear(Color.White);

                // Define a closed custom path (a simple triangle)
                using (var path = new GraphicsPath())
                {
                    path.StartFigure();
                    path.AddLine(100, 300, 200, 100);
                    path.AddLine(200, 100, 300, 300);
                    path.CloseFigure(); // closes back to the first point

                    // Rotate the coordinate system around the bitmap centre
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45f);
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Fill the path with a solid brush
                    using (var brush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                    {
                        graphics.FillPath(brush, path);
                    }

                    // Optionally draw the outline
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to \"{outputPath}\".");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
