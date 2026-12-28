using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int canvasWidth = 500;
        const int canvasHeight = 250;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "arc.png");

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

                    // Define a pen for the arc (blue, 3 pixels wide)
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Define the bounding rectangle of the ellipse from which the arc is taken
                        // Here we leave a 50‑pixel margin on each side
                        var ellipseRect = new RectangleF(50, 25, 400, 200);

                        // Draw an arc that starts at 0 degrees and sweeps 135 degrees clockwise
                        graphics.DrawArc(pen, ellipseRect, 0f, 135f);
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Arc image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine($"An error occurred while creating the arc image: {ex.Message}");
            Console.Error.WriteLine(ex);
            // Re‑throw to ensure the failure is visible to the caller/environment
            throw;
        }
    }
}
