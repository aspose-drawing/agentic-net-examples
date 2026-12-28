using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "shape.png");

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (Bitmap bitmap = new Bitmap(200, 200))
            {
                // Obtain a Graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: fill background with white
                    graphics.Clear(Color.White);

                    // Build a custom shape using a GraphicsPath
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        // Example: a simple triangle
                        // Move to the first point
                        path.StartFigure();

                        // Add line segments
                        path.AddLine(50, 150, 150, 150); // base
                        path.AddLine(150, 150, 100, 50); // right side
                        path.AddLine(100, 50, 50, 150);  // left side

                        // Close the figure to ensure the shape is sealed
                        path.CloseFigure();

                        // Draw the path with a blue pen
                        using (Pen pen = new Pen(Color.Blue, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }

                    // Save the resulting image as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
