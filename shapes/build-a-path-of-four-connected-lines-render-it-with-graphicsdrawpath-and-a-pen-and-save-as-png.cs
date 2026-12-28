using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "connected_path.png");

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(400, 300))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Improve visual quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define a pen for drawing the path
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Build a GraphicsPath consisting of four connected lines
                        using (var path = new GraphicsPath())
                        {
                            // Define the four points
                            Point[] points = new Point[]
                            {
                                new Point(50, 250),   // Start point
                                new Point(150, 50),   // Second point
                                new Point(250, 250),  // Third point
                                new Point(350, 50)    // Fourth point
                            };

                            // Add lines connecting the points sequentially
                            path.StartFigure();
                            path.AddLine(points[0], points[1]);
                            path.AddLine(points[1], points[2]);
                            path.AddLine(points[2], points[3]);
                            // No need to close the figure; we want an open polyline

                            // Render the path onto the bitmap
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow to avoid silent failure
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            throw;
        }
    }
}
