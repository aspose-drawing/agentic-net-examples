using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current working directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "translated_rectangle.png");

        // Create a 450x300 bitmap
        using (Bitmap bitmap = new Bitmap(450, 300))
        {
            // Obtain a Graphics object for drawing
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Translate the drawing origin by 15 pixels on both axes
                graphics.TranslateTransform(15f, 15f);

                // Use a blue pen; clone the static pen so we can dispose it safely
                using (Pen pen = (Pen)Pens.Blue.Clone())
                {
                    // Draw a rectangle at the translated origin
                    graphics.DrawRectangle(pen, 0, 0, 200, 100);
                }
            }

            // Save the bitmap as a PNG file
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
