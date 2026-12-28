using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputPath = "output.png";

        try
        {
            // Create a new bitmap with the desired dimensions.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object to draw on the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // 1. Fill the entire background with a solid color.
                    using (var solidBrush = new SolidBrush(Color.LightBlue))
                    {
                        graphics.FillRectangle(solidBrush, 0, 0, width, height);
                    }

                    // 2. Overlay a vertical linear gradient.
                    var rect = new RectangleF(0, 0, width, height);
                    using (var gradientBrush = new LinearGradientBrush(
                        rect,
                        Color.FromArgb(0, Color.White),          // Fully transparent at the top.
                        Color.FromArgb(180, Color.DarkBlue),    // Semi‑transparent dark blue at the bottom.
                        LinearGradientMode.Vertical))
                    {
                        graphics.FillRectangle(gradientBrush, rect);
                    }
                }

                // Save the resulting image as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to \"{outputPath}\".");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            throw;
        }
    }
}
