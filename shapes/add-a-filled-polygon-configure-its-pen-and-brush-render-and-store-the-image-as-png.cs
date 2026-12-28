using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 300;
        string outputPath = "filled_polygon.png";

        try
        {
            // Create a blank bitmap and obtain a Graphics object
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Define polygon vertices (a simple star shape)
                Point[] points = new Point[]
                {
                    new Point(200, 50),
                    new Point(240, 150),
                    new Point(350, 150),
                    new Point(260, 210),
                    new Point(300, 320),
                    new Point(200, 250),
                    new Point(100, 320),
                    new Point(140, 210),
                    new Point(50, 150),
                    new Point(160, 150)
                };

                // Configure pen (outline) and brush (fill)
                using (var pen = new Pen(Color.DarkBlue, 3))
                using (var brush = new SolidBrush(Color.FromArgb(180, Color.Gold)))
                {
                    // Fill the polygon
                    graphics.FillPolygon(brush, points);
                    // Draw the polygon outline
                    graphics.DrawPolygon(pen, points);
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            return 0; // success
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the polygon image:");
            Console.Error.WriteLine(ex);
            return 1; // failure
        }
    }
}
