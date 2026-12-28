using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string inputPath = Path.Combine(Environment.CurrentDirectory, "input.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple bitmap that will serve as the input image
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with white
                    g.Clear(Color.White);
                }

                // Save the bitmap as a BMP file (any format works for the demo)
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // ---------------------------------------------------------------
            // Step 2: Load the bitmap, draw an arc and a Bezier spline on it
            // ---------------------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define the rectangle that bounds the arc
                    var arcRect = new RectangleF(20f, 20f, 160f, 160f);
                    // Define points for the Bezier spline
                    var pt1 = new PointF(20f, 180f);   // start point
                    var pt2 = new PointF(80f, 20f);    // first control point
                    var pt3 = new PointF(120f, 180f);  // second control point
                    var pt4 = new PointF(180f, 20f);   // end point

                    // Create pens (they implement IDisposable, so we dispose them)
                    using (var penArc = new Pen(Color.Blue, 2f))
                    using (var penBezier = new Pen(Color.Red, 2f))
                    {
                        // Draw a half‑circle arc (0° to 180°)
                        graphics.DrawArc(penArc, arcRect, 0f, 180f);

                        // Draw the Bezier spline
                        graphics.DrawBezier(penBezier, pt1, pt2, pt3, pt4);
                    }
                }

                // -----------------------------------------------------------
                // Step 3: Save the modified image as a PNG file
                // -----------------------------------------------------------
                image.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine("Image processing completed successfully.");
            Console.WriteLine($"Input bitmap:  {inputPath}");
            Console.WriteLine($"Output PNG:    {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
