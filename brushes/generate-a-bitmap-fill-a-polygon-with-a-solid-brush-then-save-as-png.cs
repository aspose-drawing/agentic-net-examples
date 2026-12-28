using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            const int width = 200;
            const int height = 200;

            // Create a blank bitmap
            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);

            // Fill background
            graphics.Clear(Color.White);

            // Define polygon vertices
            Point[] polygonPoints = new Point[]
            {
                new Point(50, 150),
                new Point(150, 150),
                new Point(100, 50)
            };

            // Fill the polygon with a solid brush
            using var fillBrush = new SolidBrush(Color.CornflowerBlue);
            graphics.FillPolygon(fillBrush, polygonPoints);

            // Optional: draw the polygon outline
            using var outlinePen = new Pen(Color.Black, 2);
            graphics.DrawPolygon(outlinePen, polygonPoints);

            // Save as PNG
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "polygon.png");
            bitmap.Save(outputPath, ImageFormat.Png);

            Console.WriteLine($"Polygon image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the polygon image:");
            Console.Error.WriteLine(ex);
        }
    }
}
