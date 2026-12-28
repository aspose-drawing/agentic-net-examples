using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "shape.png");

        try
        {
            // Create a bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object to draw on the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white
                    graphics.Clear(Color.White);

                    // Define points that form a connected shape (a simple star)
                    Point[] points = new Point[]
                    {
                        new Point(100, 20),
                        new Point(120, 80),
                        new Point(180, 80),
                        new Point(130, 120),
                        new Point(150, 180),
                        new Point(100, 140),
                        new Point(50, 180),
                        new Point(70, 120),
                        new Point(20, 80),
                        new Point(80, 80),
                        new Point(100, 20) // Closing point to complete the shape
                    };

                    // Use a blue pen for drawing
                    using (var pen = new Pen(Color.Blue))
                    {
                        // Draw line segments between each consecutive pair of points
                        for (int i = 0; i < points.Length - 1; i++)
                        {
                            graphics.DrawLine(pen, points[i], points[i + 1]);
                        }
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex);
        }
    }
}
