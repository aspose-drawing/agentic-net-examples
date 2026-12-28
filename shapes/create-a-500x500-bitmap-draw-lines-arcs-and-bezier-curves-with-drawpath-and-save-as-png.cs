using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 500;
        const int height = 500;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Build a complex path containing a line, an arc, and a Bezier curve
                    using (var path = new GraphicsPath())
                    {
                        // Straight line
                        path.StartFigure();
                        path.AddLine(50, 50, 450, 50);
                        path.CloseFigure();

                        // Arc (half ellipse)
                        path.StartFigure();
                        path.AddArc(100, 100, 300, 200, 0, 180);
                        path.CloseFigure();

                        // Bezier curve
                        path.StartFigure();
                        path.AddBezier(50, 400, 150, 300, 350, 500, 450, 400);
                        path.CloseFigure();

                        // Draw the constructed path with a blue pen
                        using (var pen = new Pen(Color.Blue, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to save the image file.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
