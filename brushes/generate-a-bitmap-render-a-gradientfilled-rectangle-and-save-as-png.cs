using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputFile = "gradient.png";

        try
        {
            // Create a bitmap with the desired dimensions.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background.
                    graphics.Clear(Color.White);

                    // Define a horizontal linear gradient from blue to light blue.
                    var rect = new Rectangle(0, 0, width, height);
                    using (var gradientBrush = new LinearGradientBrush(
                               rect,
                               Color.Blue,
                               Color.LightBlue,
                               LinearGradientMode.Horizontal))
                    {
                        // Fill the rectangle with the gradient.
                        graphics.FillRectangle(gradientBrush, rect);
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Gradient image successfully saved to \"{outputFile}\".");
            return 0;
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine("An error occurred while creating the gradient image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
