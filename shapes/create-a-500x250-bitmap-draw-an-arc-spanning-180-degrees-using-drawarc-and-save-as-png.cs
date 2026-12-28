using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int canvasWidth = 500;
        const int canvasHeight = 250;
        const string outputFile = "arc.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: fill background with white for visibility
                    graphics.Clear(Color.White);

                    // Define the bounding rectangle of the ellipse from which the arc will be taken
                    var ellipseBounds = new RectangleF(50, 50, 400, 150);

                    // Create a pen (blue, 3‑pixel width) for the arc
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Draw a 180‑degree arc (half ellipse) starting at 0 degrees
                        graphics.DrawArc(pen, ellipseBounds, 0f, 180f);
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Arc image successfully saved to \"{outputFile}\".");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"Failed to create arc image: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }
}
