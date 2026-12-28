using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const int penWidth = 5;
        const string outputFile = "cross.png";

        try
        {
            // Create a new bitmap and fill it with white background
            using (var bitmap = new Bitmap(width, height))
            {
                using (var fillGraphics = Graphics.FromImage(bitmap))
                {
                    fillGraphics.Clear(Color.White);
                }

                // Draw the cross with a blue pen of width 5
                using (var drawGraphics = Graphics.FromImage(bitmap))
                using (var pen = new Pen(Color.Blue, penWidth))
                {
                    // Diagonal from top‑left to bottom‑right
                    drawGraphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                    // Diagonal from top‑right to bottom‑left
                    drawGraphics.DrawLine(pen, width - 1, 0, 0, height - 1);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Cross image successfully saved to \"{outputFile}\".");
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it
            Console.Error.WriteLine("An error occurred while creating the cross image:");
            Console.Error.WriteLine(ex);
        }
    }
}
