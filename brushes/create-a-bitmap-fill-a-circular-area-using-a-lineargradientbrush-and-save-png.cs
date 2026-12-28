using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file name (relative to the current directory)
        string outputFileName = Path.Combine(Directory.GetCurrentDirectory(), "circular_gradient.png");

        // Image dimensions
        const int width = 400;
        const int height = 400;

        try
        {
            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define the rectangle that bounds the circle
                    Rectangle circleRect = new Rectangle(0, 0, width, height);

                    // Create a linear gradient brush from red (top‑left) to blue (bottom‑right)
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        circleRect,
                        Color.Red,
                        Color.Blue,
                        45f)) // 45 degrees gives a diagonal gradient
                    {
                        // Fill an ellipse (circle) that fits the rectangle using the gradient brush
                        graphics.FillEllipse(brush, circleRect);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFileName, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully created and saved to: {outputFileName}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them silently
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
