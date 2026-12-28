using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "s_curve.png");

        try
        {
            // Create a 600x400 bitmap
            using (Bitmap bitmap = new Bitmap(600, 400))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Enable high‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Optional: fill background with white
                    graphics.Clear(Color.White);

                    // Create a blue pen with a reasonable thickness
                    using (Pen pen = new Pen(Color.Blue, 3))
                    {
                        // Define the four points that form an S‑shaped Bézier curve
                        PointF pt1 = new PointF(50f, 200f);   // start point (left middle)
                        PointF pt2 = new PointF(150f, 50f);   // first control point (upper left)
                        PointF pt3 = new PointF(450f, 350f);  // second control point (lower right)
                        PointF pt4 = new PointF(550f, 200f);  // end point (right middle)

                        // Draw the curve
                        graphics.DrawBezier(pen, pt1, pt2, pt3, pt4);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"S‑shaped Bézier curve saved successfully to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
