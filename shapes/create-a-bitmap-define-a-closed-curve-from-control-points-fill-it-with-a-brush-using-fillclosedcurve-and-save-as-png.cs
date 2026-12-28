using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 200;
        string outputFileName = "closed_curve.png";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

        try
        {
            // Create a bitmap that will hold the drawing.
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background.
                    graphics.Clear(Color.White);

                    // Define control points for the closed curve.
                    // This example creates a simple five‑pointed star‑like shape.
                    PointF[] points = new PointF[]
                    {
                        new PointF(100f, 20f),
                        new PointF(120f, 80f),
                        new PointF(180f, 80f),
                        new PointF(130f, 120f),
                        new PointF(150f, 180f),
                        new PointF(100f, 140f),
                        new PointF(50f, 180f),
                        new PointF(70f, 120f),
                        new PointF(20f, 80f),
                        new PointF(80f, 80f)
                    };

                    // Create a brush to fill the curve.
                    using (SolidBrush fillBrush = new SolidBrush(Color.CornflowerBlue))
                    {
                        // Fill the closed cardinal spline curve.
                        // Using FillMode.Alternate for demonstration; tension left at default (0.5f).
                        graphics.FillClosedCurve(fillBrush, points, FillMode.Alternate);
                    }

                    // Optionally draw the outline of the curve.
                    using (Pen outlinePen = new Pen(Color.DarkBlue, 2f))
                    {
                        graphics.DrawClosedCurve(outlinePen, points);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
