using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 450;
        const int height = 300;
        const int translateOffset = 40;
        const string outputFile = "translated_rectangle.png";

        try
        {
            // Create a new bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white for visibility
                    graphics.Clear(Color.White);

                    // Translate the coordinate system by the specified offset
                    graphics.TranslateTransform(translateOffset, translateOffset);

                    // Draw a blue rectangle at the origin (will appear offset due to translation)
                    var rect = new Rectangle(0, 0, 200, 100);
                    graphics.DrawRectangle(Pens.Blue, rect);
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
