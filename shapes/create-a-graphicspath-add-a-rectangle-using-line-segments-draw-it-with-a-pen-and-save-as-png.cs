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

            // Create a blank bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Build a rectangle using line segments in a GraphicsPath
                    using (var path = new GraphicsPath())
                    {
                        int rectX = 50;
                        int rectY = 50;
                        int rectW = 100;
                        int rectH = 100;

                        Point p1 = new Point(rectX, rectY);
                        Point p2 = new Point(rectX + rectW, rectY);
                        Point p3 = new Point(rectX + rectW, rectY + rectH);
                        Point p4 = new Point(rectX, rectY + rectH);

                        path.StartFigure();
                        path.AddLine(p1, p2);
                        path.AddLine(p2, p3);
                        path.AddLine(p3, p4);
                        path.CloseFigure(); // closes back to p1

                        // Draw the path with a blue pen
                        graphics.DrawPath(Pens.Blue, path);
                    }
                }

                // Save the result as PNG
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "rectangle.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
