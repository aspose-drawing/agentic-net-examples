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
        const int height = 400;
        const string outputFileName = "gradient_polygon.png";

        try
        {
            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white.
                    graphics.Clear(Color.White);

                    // Define the polygon points.
                    PointF[] polygonPoints = new PointF[]
                    {
                        new PointF(200f, 50f),   // Top vertex
                        new PointF(350f, 350f),  // Bottom‑right vertex
                        new PointF(50f, 350f)    // Bottom‑left vertex
                    };

                    // Create a PathGradientBrush that fills the polygon.
                    using (var pathBrush = new PathGradientBrush(polygonPoints))
                    {
                        // Set the center color and the surrounding colors.
                        pathBrush.CenterColor = Color.Yellow;
                        pathBrush.SurroundColors = new[] { Color.Blue };

                        // Optionally adjust the center point (defaults to centroid).
                        pathBrush.CenterPoint = new PointF(200f, 180f);

                        // Fill the polygon with the gradient brush.
                        graphics.FillPolygon(pathBrush, polygonPoints);
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputFileName, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty.
            if (File.Exists(outputFileName))
            {
                var info = new FileInfo(outputFileName);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputFileName}' ({info.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"File '{outputFileName}' was created but is empty.");
                    Environment.Exit(1);
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the output file '{outputFileName}'.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
