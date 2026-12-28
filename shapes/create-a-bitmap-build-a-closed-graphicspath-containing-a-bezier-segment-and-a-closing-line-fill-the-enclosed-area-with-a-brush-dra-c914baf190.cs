using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "BezierPath.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background
                    graphics.Clear(Color.White);

                    // Build a closed GraphicsPath with a Bezier segment and a closing line
                    using (var path = new GraphicsPath())
                    {
                        // Define points for the Bezier curve
                        PointF p0 = new PointF(50f, 150f); // start point
                        PointF p1 = new PointF(50f, 50f);  // first control point
                        PointF p2 = new PointF(150f, 50f); // second control point
                        PointF p3 = new PointF(150f, 150f); // end point

                        // Add the Bezier segment
                        path.AddBezier(p0, p1, p2, p3);

                        // Add a line that closes the shape back to the start point
                        path.AddLine(p3, p0);

                        // Ensure the figure is closed (good practice)
                        path.CloseFigure();

                        // Fill the interior of the path
                        using (var fillBrush = new SolidBrush(Color.LightBlue))
                        {
                            graphics.FillPath(fillBrush, path);
                        }

                        // Draw the outline of the path
                        using (var outlinePen = new Pen(Color.DarkBlue, 2))
                        {
                            graphics.DrawPath(outlinePen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputFile) && new FileInfo(outputFile).Length > 0)
            {
                Console.WriteLine($"Image successfully saved to: {outputFile}");
            }
            else
            {
                Console.Error.WriteLine("Image file was not created or is empty.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
