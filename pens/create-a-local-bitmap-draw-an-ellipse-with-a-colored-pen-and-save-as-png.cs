using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define the output file path.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "ellipse.png");

        try
        {
            // Create a bitmap to draw on.
            using (Bitmap bitmap = new Bitmap(200, 200))
            {
                // Obtain a graphics object from the bitmap.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Improve visual quality.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Draw an ellipse with a blue pen.
                    using (Pen pen = new Pen(Color.Blue, 5))
                    {
                        graphics.DrawEllipse(pen, 20, 20, 160, 160);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify the saved image.
            using (Bitmap result = new Bitmap(outputFile))
            {
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
                Console.WriteLine($"Dimensions: {result.Width}x{result.Height} pixels.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
