using System;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const int circleCount = 6;
        const int margin = 20;
        const string outputFile = "concentric_circles.png";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Determine the maximum radius that fits within the bitmap
                    int maxRadius = Math.Min(width, height) / 2 - margin;
                    int step = maxRadius / circleCount;

                    // Draw concentric circles from outermost to innermost
                    for (int i = 0; i < circleCount; i++)
                    {
                        int radius = maxRadius - i * step;
                        int diameter = radius * 2;
                        int x = (width - diameter) / 2;
                        int y = (height - diameter) / 2;

                        // Create a color that changes with each circle
                        int alpha = 255 - i * (255 / circleCount);
                        Color fillColor = Color.FromArgb(alpha, 30 + i * 35, 100, 200 - i * 30);

                        using (var brush = new SolidBrush(fillColor))
                        {
                            graphics.FillEllipse(brush, x, y, diameter, diameter);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to \"{outputFile}\"");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
