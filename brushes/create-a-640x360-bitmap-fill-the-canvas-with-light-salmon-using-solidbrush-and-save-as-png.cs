using System;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 640;
        const int height = 360;
        const string outputFile = "light_salmon.png";

        try
        {
            // Create a bitmap with the desired dimensions.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define LightSalmon color (ARGB: 255, 255, 160, 122).
                    var lightSalmon = Color.FromArgb(255, 255, 160, 122);

                    // Fill the entire canvas with LightSalmon.
                    using (var brush = new SolidBrush(lightSalmon))
                    {
                        graphics.FillRectangle(brush, 0, 0, width, height);
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to \"{outputFile}\".");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
