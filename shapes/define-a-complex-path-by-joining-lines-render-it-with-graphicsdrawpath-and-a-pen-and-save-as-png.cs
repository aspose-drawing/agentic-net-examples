using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Define output file path relative to the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "complex_path.png");

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(200, 200))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Build a complex path using several connected lines
                    using (var path = new GraphicsPath())
                    {
                        // Define points that form a star‑like shape
                        Point[] points = new Point[]
                        {
                            new Point(100, 20),   // Top
                            new Point(120, 80),
                            new Point(180, 80),
                            new Point(130, 120),
                            new Point(150, 180),
                            new Point(100, 140),
                            new Point(50, 180),
                            new Point(70, 120),
                            new Point(20, 80),
                            new Point(80, 80),
                            new Point(100, 20)    // Close back to top
                        };

                        // Start a new figure and add the lines
                        path.StartFigure();
                        path.AddLines(points);
                        path.CloseFigure();

                        // Create a pen for drawing the path
                        using (var pen = new Pen(Color.DarkBlue, 3))
                        {
                            // Optional: make joins look nicer
                            pen.LineJoin = LineJoin.Round;

                            // Render the path onto the bitmap
                            graphics.DrawPath(pen, path);
                        }
                    }

                    // Save the resulting image as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
