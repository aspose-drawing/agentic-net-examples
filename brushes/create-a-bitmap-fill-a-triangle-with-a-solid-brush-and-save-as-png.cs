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
            // Define output file path (relative to the current working directory)
            string outputPath = Path.Combine(Environment.CurrentDirectory, "triangle.png");

            // Create a bitmap and draw the triangle
            using (var bitmap = new Bitmap(200, 200))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear the canvas to white
                graphics.Clear(Color.White);

                // Define the three vertices of the triangle
                Point[] trianglePoints = new Point[]
                {
                    new Point(100, 20),   // Top vertex
                    new Point(20, 180),   // Bottom‑left vertex
                    new Point(180, 180)   // Bottom‑right vertex
                };

                // Fill the triangle with a solid brush
                using (var brush = new SolidBrush(Color.CornflowerBlue))
                {
                    graphics.FillPolygon(brush, trianglePoints);
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Triangle image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them silently
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
