using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            const int width = 200;
            const int height = 200;

            // Create a blank bitmap to draw on
            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);

            // Build a triangle path
            using var trianglePath = new GraphicsPath();
            trianglePath.StartFigure();
            trianglePath.AddLine(50, 150, 150, 150); // base
            trianglePath.AddLine(150, 150, 100, 50); // right side
            trianglePath.AddLine(100, 50, 50, 150);  // left side
            trianglePath.CloseFigure();

            // Draw the path with a blue pen
            using var pen = new Pen(Color.Blue, 2);
            graphics.DrawPath(pen, trianglePath);

            // Save the result as PNG
            string outputFile = Path.Combine(Environment.CurrentDirectory, "triangle.png");
            bitmap.Save(outputFile, ImageFormat.Png);

            Console.WriteLine($"Triangle image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the triangle image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
