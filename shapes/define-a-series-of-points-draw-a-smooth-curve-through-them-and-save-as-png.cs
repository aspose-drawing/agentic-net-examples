using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 600;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "smooth_curve.png");

        try
        {
            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.White);

                    // Define a series of points through which the curve will pass
                    PointF[] points = new PointF[]
                    {
                        new PointF(100, 500),
                        new PointF(200, 100),
                        new PointF(300, 400),
                        new PointF(400, 150),
                        new PointF(500, 450),
                        new PointF(600, 200),
                        new PointF(700, 500)
                    };

                    // Draw a smooth spline that passes through the points
                    g.DrawCurve(Pens.Blue, points);

                    // Optionally, draw the control points for visual reference
                    const float radius = 4f;
                    foreach (var pt in points)
                    {
                        g.FillEllipse(Brushes.Blue, pt.X - radius, pt.Y - radius, radius * 2, radius * 2);
                    }
                }

                // Save the bitmap as PNG using System.Drawing.Imaging.ImageFormat
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Smooth curve image saved successfully to: {outputFile}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
