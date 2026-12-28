using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file will be created in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ellipses.png");

        try
        {
            // Create a 720x480 bitmap with 32‑bit ARGB pixel format.
            using (var bitmap = new Bitmap(720, 480, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White); // optional background

                    // Define three overlapping ellipses with different pen widths.
                    using (var penRed   = new Pen(Color.Red,   5))
                    using (var penGreen = new Pen(Color.Green, 10))
                    using (var penBlue  = new Pen(Color.Blue,  15))
                    {
                        // First ellipse.
                        graphics.DrawEllipse(penRed,
                            new Rectangle(50, 50, 300, 200));

                        // Second ellipse (overlaps the first).
                        graphics.DrawEllipse(penGreen,
                            new Rectangle(200, 120, 300, 200));

                        // Third ellipse (overlaps the others).
                        graphics.DrawEllipse(penBlue,
                            new Rectangle(350, 30, 300, 200));
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written.
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An exception occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
