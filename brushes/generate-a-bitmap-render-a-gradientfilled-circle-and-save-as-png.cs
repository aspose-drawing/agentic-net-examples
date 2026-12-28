using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputPath = "gradient_circle.png";

        try
        {
            // Create a bitmap with 32‑bit ARGB pixel format
            using (Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define the bounding rectangle for the circle
                    RectangleF circleRect = new RectangleF(0, 0, width, height);

                    // Create a linear gradient brush (red to blue, diagonal)
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        circleRect,
                        Color.Red,
                        Color.Blue,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the ellipse (circle) with the gradient brush
                        graphics.FillEllipse(gradientBrush, circleRect);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them silently
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
