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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "bezier.png");

        try
        {
            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define a semi‑transparent brush for filling the area.
                    using (var fillBrush = new SolidBrush(Color.FromArgb(128, Color.LightCoral)))
                    {
                        // Define a solid pen for the curve outline.
                        using (var curvePen = new Pen(Color.DarkBlue, 3))
                        {
                            // Create a path that contains the Bezier spline.
                            using (var bezierPath = new GraphicsPath())
                            {
                                // Four points that define the Bezier curve.
                                PointF p1 = new PointF(50, 250);
                                PointF p2 = new PointF(150, 50);
                                PointF p3 = new PointF(250, 250);
                                PointF p4 = new PointF(350, 50);

                                // Add the Bezier segment to the path.
                                bezierPath.AddBezier(p1, p2, p3, p4);

                                // Fill the area enclosed by the path.
                                graphics.FillPath(fillBrush, bezierPath);

                                // Draw the curve outline.
                                graphics.DrawPath(curvePen, bezierPath);
                            }
                        }
                    }

                    // Optional: fill the background with a solid color before drawing.
                    // (If you want a distinct background, uncomment the following lines.)
                    //using (var backgroundBrush = new SolidBrush(Color.White))
                    //{
                    //    graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                    //}
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written.
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                Console.WriteLine($"Image successfully saved to \"{outputPath}\" ({info.Length} bytes).");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
