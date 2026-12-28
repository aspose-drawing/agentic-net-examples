using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            const int width = 200;
            const int height = 200;

            // Create a new bitmap with the desired size.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white so the arc is visible.
                    graphics.Clear(Color.White);

                    // Enable anti‑aliasing for smoother curves.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define a pen for drawing the arc.
                    using (var pen = new Pen(Color.Blue, 5))
                    {
                        // Define the bounding rectangle of the arc.
                        var rect = new Rectangle(20, 20, width - 40, height - 40);

                        // Draw an arc starting at 0 degrees and sweeping 270 degrees.
                        graphics.DrawArc(pen, rect, 0, 270);
                    }
                }

                // Determine a safe relative path for the output file.
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "arc.png");

                // Save the bitmap as a PNG image.
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Arc image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
