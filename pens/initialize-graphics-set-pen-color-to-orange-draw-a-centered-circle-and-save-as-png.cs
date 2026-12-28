using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image size
        const int width = 200;
        const int height = 200;
        const int margin = 10; // margin from the edge

        // Create a bitmap that will serve as the drawing surface
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white
                graphics.Clear(Color.White);

                // Create an orange pen with a reasonable thickness
                using (var pen = new Pen(Color.Orange, 5))
                {
                    // Calculate the rectangle that bounds the centered circle
                    int diameter = Math.Min(width, height) - 2 * margin;
                    var rect = new Rectangle(margin, margin, diameter, diameter);

                    // Draw the circle (ellipse with equal width and height)
                    graphics.DrawEllipse(pen, rect);
                }
            }

            // Determine a safe relative output path
            string outputPath = Path.Combine(Environment.CurrentDirectory, "circle.png");

            // Save the bitmap as a PNG using System.Drawing.Imaging.ImageFormat
            bitmap.Save(outputPath, ImageFormat.Png);

            Console.WriteLine($"Circle image successfully saved to: {outputPath}");
        }
    }
}
