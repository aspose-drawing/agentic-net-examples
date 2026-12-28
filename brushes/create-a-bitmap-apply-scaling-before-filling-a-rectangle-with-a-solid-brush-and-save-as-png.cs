using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int canvasWidth = 200;
        const int canvasHeight = 200;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "scaled_rectangle.png");

        try
        {
            // Create a blank bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear the background to white.
                    graphics.Clear(Color.White);

                    // Apply a scaling transformation before any drawing.
                    // This example scales horizontally by 0.5 (half width) and vertically by 2.0 (double height).
                    graphics.ScaleTransform(0.5f, 2.0f);

                    // Define the rectangle in the *unscaled* coordinate space.
                    var rect = new RectangleF(20, 20, 100, 50);

                    // Fill the rectangle with a solid blue brush.
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        graphics.FillRectangle(brush, rect);
                    }
                }

                // Save the resulting image as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
