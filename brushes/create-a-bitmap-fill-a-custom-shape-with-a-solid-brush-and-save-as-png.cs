using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 300;
        const string outputPath = "custom_shape.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using var bitmap = new Bitmap(width, height);
            // Obtain a Graphics object from the bitmap.
            using var graphics = Graphics.FromImage(bitmap);
            // Clear background to white.
            graphics.Clear(Color.White);

            // Define a custom star shape using a GraphicsPath.
            using var starPath = new GraphicsPath();

            // Star points (5-pointed star) relative to the bitmap size.
            PointF[] starPoints = new PointF[]
            {
                new PointF(width * 0.5f, height * 0.1f),
                new PointF(width * 0.61f, height * 0.38f),
                new PointF(width * 0.9f, height * 0.38f),
                new PointF(width * 0.68f, height * 0.58f),
                new PointF(width * 0.79f, height * 0.9f),
                new PointF(width * 0.5f, height * 0.7f),
                new PointF(width * 0.21f, height * 0.9f),
                new PointF(width * 0.32f, height * 0.58f),
                new PointF(width * 0.1f, height * 0.38f),
                new PointF(width * 0.39f, height * 0.38f)
            };
            starPath.AddPolygon(starPoints);

            // Create a solid brush with a custom color.
            using var brush = new SolidBrush(Color.FromArgb(255, 30, 144, 255)); // DodgerBlue

            // Fill the custom shape.
            graphics.FillPath(brush, starPath);

            // Optionally draw the outline.
            using var pen = new Pen(Color.Black, 2);
            graphics.DrawPath(pen, starPath);

            // Save the bitmap as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Image saved successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
