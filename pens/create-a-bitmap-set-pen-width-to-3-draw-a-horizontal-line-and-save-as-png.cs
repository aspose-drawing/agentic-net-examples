using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D; // Optional advanced drawing features

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        const int penWidth = 3;
        const string outputFile = "horizontal_line.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear the background to white.
                    graphics.Clear(Color.White);

                    // Create a pen with the desired width and color.
                    using (var pen = new Pen(Color.Black, penWidth))
                    {
                        // Draw a horizontal line across the middle of the bitmap.
                        int y = height / 2;
                        graphics.DrawLine(pen, 0, y, width, y);
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
