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
            const int width = 400;
            const int height = 400;

            // Create a blank bitmap.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background.
                    graphics.Clear(Color.White);

                    // Move origin to the center, rotate, then move back.
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45f); // rotate 45 degrees
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Define the rectangle to fill.
                    var rect = new RectangleF(50f, 50f, 300f, 300f);

                    // Create a linear gradient brush (blue to red, diagonal).
                    using (var gradientBrush = new LinearGradientBrush(
                        rect,
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the rectangle with the gradient.
                        graphics.FillRectangle(gradientBrush, rect);
                    }
                }

                // Save the result as PNG.
                string outputPath = Path.Combine(Environment.CurrentDirectory, "rotated_gradient.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
