using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path relative to the executable directory
        string outputFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "circle.png");

        // Create a bitmap to draw on
        using (Bitmap bitmap = new Bitmap(200, 200))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white
                graphics.Clear(Color.White);

                // Create a pen with desired width and color
                using (Pen pen = new Pen(Color.Blue, 5))
                {
                    // Define the bounding rectangle for the circle (ellipse with equal width/height)
                    RectangleF bounds = new RectangleF(50, 50, 100, 100);

                    // Draw the ellipse (circle) onto the graphics surface
                    graphics.DrawEllipse(pen, bounds);
                }
            }

            // Save the bitmap as PNG using the built‑in ImageFormat.Png
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        Console.WriteLine($"Circle image saved successfully to: {outputFile}");
    }
}
