using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "bezier.png");

        // Create bitmap and draw the Bezier curve
        using (var bitmap = new Bitmap(width, height))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: fill background with white for better visibility
                graphics.Clear(Color.White);

                // Create a blue pen with a reasonable thickness
                using (var pen = new Pen(Color.Blue, 3))
                {
                    // Define the four points of the Bezier spline
                    PointF pt1 = new PointF(50f, 150f);   // start point
                    PointF pt2 = new PointF(200f, 20f);   // first control point
                    PointF pt3 = new PointF(600f, 20f);   // second control point
                    PointF pt4 = new PointF(750f, 150f);  // end point

                    // Draw the curve
                    graphics.DrawBezier(pen, pt1, pt2, pt3, pt4);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Bezier curve image saved to: {outputPath}");
    }
}
