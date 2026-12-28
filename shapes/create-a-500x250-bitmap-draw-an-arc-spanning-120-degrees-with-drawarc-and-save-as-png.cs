using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 500;
        const int height = 250;
        const string outputPath = "arc.png";

        try
        {
            // Create a bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Define the ellipse bounds for the arc (with margin)
                    var rect = new RectangleF(50f, 50f, 400f, 150f);

                    // Draw the arc (start angle 0°, sweep 120°) using a blue pen
                    using (var pen = new Pen(Color.Blue, 1f))
                    {
                        graphics.DrawArc(pen, rect, 0f, 120f);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Arc image successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any error; do not swallow the exception
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
