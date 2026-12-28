using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 720;
        const int height = 480;
        const string outputFile = "ellipses.png";

        try
        {
            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white.
                    graphics.Clear(Color.White);

                    // Define pens with different colors and a reasonable width.
                    using (var penRed = new Pen(Color.Red, 5))
                    using (var penGreen = new Pen(Color.Green, 5))
                    using (var penBlue = new Pen(Color.Blue, 5))
                    {
                        // First ellipse.
                        var rect1 = new Rectangle(100, 80, 300, 200);
                        graphics.DrawEllipse(penRed, rect1);

                        // Second ellipse overlapping the first.
                        var rect2 = new Rectangle(200, 150, 300, 200);
                        graphics.DrawEllipse(penGreen, rect2);

                        // Third ellipse overlapping the previous ones.
                        var rect3 = new Rectangle(150, 220, 300, 200);
                        graphics.DrawEllipse(penBlue, rect3);
                    }

                    // Save the bitmap as a PNG file.
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            return 0;
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
