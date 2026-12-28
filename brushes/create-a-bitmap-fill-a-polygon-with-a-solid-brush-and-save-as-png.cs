using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "filled_polygon.png");

        try
        {
            // Create a new bitmap with a white background
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Clear the bitmap to white
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);

                    // Define polygon points (a simple star shape)
                    PointF[] points = new PointF[]
                    {
                        new PointF(200, 30),
                        new PointF(240, 150),
                        new PointF(360, 150),
                        new PointF(260, 210),
                        new PointF(300, 330),
                        new PointF(200, 250),
                        new PointF(100, 330),
                        new PointF(140, 210),
                        new PointF(40, 150),
                        new PointF(160, 150)
                    };

                    // Create a solid brush (light blue)
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, 149, 237))) // CornflowerBlue
                    {
                        // Fill the polygon
                        g.FillPolygon(brush, points);
                    }

                    // Optionally draw the polygon outline
                    using (Pen pen = new Pen(Color.Black, 2))
                    {
                        g.DrawPolygon(pen, points);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Polygon image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the polygon image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
