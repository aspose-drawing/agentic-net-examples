using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file name in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "circle.png");

        // Create a bitmap to draw on (200x200 pixels, white background)
        using (Bitmap bitmap = new Bitmap(200, 200))
        {
            // Fill the bitmap with a solid white background
            using (Graphics bgGraphics = Graphics.FromImage(bitmap))
            {
                bgGraphics.Clear(Color.White);
            }

            // Obtain a Graphics object for drawing
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Improve rendering quality
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Create a blue pen with a width of 5 pixels
                using (Pen pen = new Pen(Color.Blue, 5))
                {
                    // Define a rectangle that will bound the circle
                    // Leave a margin so the stroke is fully visible
                    int margin = 10;
                    Rectangle circleRect = new Rectangle(
                        margin,
                        margin,
                        bitmap.Width - 2 * margin,
                        bitmap.Height - 2 * margin);

                    // Draw the circle (ellipse with equal width and height)
                    graphics.DrawEllipse(pen, circleRect);
                }
            }

            // Save the resulting image as PNG
            try
            {
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Circle image successfully saved to: {outputFile}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to save the image: {ex.Message}");
                // Re‑throw to avoid silent failure
                throw;
            }
        }
    }
}
