using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define bitmap size
        const int bitmapWidth = 300;
        const int bitmapHeight = 200;

        // Create a new bitmap
        using (var bitmap = new Bitmap(bitmapWidth, bitmapHeight))
        {
            // Obtain a Graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white for visibility
                graphics.Clear(Color.White);

                // Translate the drawing origin 100 pixels to the right
                graphics.TranslateTransform(100, 0);

                // Create a blue pen (2 pixels wide) and draw a vertical line
                using (var pen = new Pen(Color.Blue, 2))
                {
                    graphics.DrawLine(pen, 0, 0, 0, bitmapHeight);
                }
            }

            // Save the bitmap as a PNG file in the current directory
            const string outputFileName = "translated_line.png";
            bitmap.Save(outputFileName, ImageFormat.Png);
            Console.WriteLine($"Image successfully saved to '{outputFileName}'.");
        }
    }
}
