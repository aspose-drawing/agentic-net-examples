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
            const int width = 200;
            const int height = 200;

            // Create a bitmap that will serve as the drawing surface.
            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);

            // Fill background.
            graphics.Clear(Color.White);

            // Build a simple triangular path.
            using var path = new GraphicsPath();
            path.StartFigure();
            path.AddLine(50, 150, 150, 150);
            path.AddLine(150, 150, 100, 50);
            path.AddLine(100, 50, 50, 150);
            path.CloseFigure();

            // Configure a pen.
            using var pen = new Pen(Color.Blue, 3)
            {
                LineJoin = LineJoin.Round
            };

            // Render the path onto the bitmap.
            graphics.DrawPath(pen, path);

            // Determine output file path (relative to the current directory).
            string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_path.png");

            // Save as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
