using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 550;
        const int height = 550;
        const string outputPath = "bezier.png";

        try
        {
            // Create a bitmap with the desired size
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define 13 points (5 endpoints + 8 control points) for 4 cubic Bézier segments
                    PointF[] points = new PointF[]
                    {
                        new PointF(50, 500),   // Endpoint 0 (start)

                        new PointF(150, 100),  // Control 1 for segment 0
                        new PointF(250, 100),  // Control 2 for segment 0
                        new PointF(350, 500),  // Endpoint 1 (end of segment 0)

                        new PointF(450, 900),  // Control 1 for segment 1 (outside canvas, will be clipped)
                        new PointF(550, 100),  // Control 2 for segment 1
                        new PointF(650, 500),  // Endpoint 2 (end of segment 1, partially outside)

                        new PointF(750, 900),  // Control 1 for segment 2 (outside)
                        new PointF(850, 100),  // Control 2 for segment 2
                        new PointF(950, 500),  // Endpoint 3 (end of segment 2, outside)

                        new PointF(1050, 900), // Control 1 for segment 3 (outside)
                        new PointF(1150, 100), // Control 2 for segment 3
                        new PointF(1250, 500)  // Endpoint 4 (final end, outside)
                    };

                    // Clamp points to stay inside the canvas
                    for (int i = 0; i < points.Length; i++)
                    {
                        points[i].X = Math.Clamp(points[i].X, 0, width);
                        points[i].Y = Math.Clamp(points[i].Y, 0, height);
                    }

                    // Draw the series of Bézier curves using a blue pen
                    using (Pen pen = new Pen(Color.Blue))
                    {
                        graphics.DrawBeziers(pen, points);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the Bézier image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
