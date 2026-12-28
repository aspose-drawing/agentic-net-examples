using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        // Determine a safe relative path for the output PNG.
        string outputFileName = "arc.png";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

        // Create a bitmap to draw on.
        using (Bitmap bitmap = new Bitmap(200, 200))
        {
            // Obtain a Graphics object from the bitmap.
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve visual quality.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Create a pen for drawing the arc.
                using (Pen pen = new Pen(Color.Blue, 3))
                {
                    // Define the bounding rectangle of the ellipse.
                    RectangleF rect = new RectangleF(20, 20, 160, 160);

                    // Draw an arc: start at 0 degrees, sweep 270 degrees clockwise.
                    graphics.DrawArc(pen, rect, 0f, 270f);
                }
            }

            // Save the bitmap as a PNG file.
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created.
        if (!File.Exists(outputPath))
        {
            throw new InvalidOperationException($"Failed to create the PNG file at '{outputPath}'.");
        }

        Console.WriteLine($"Arc image successfully saved to: {outputPath}");
    }
}
