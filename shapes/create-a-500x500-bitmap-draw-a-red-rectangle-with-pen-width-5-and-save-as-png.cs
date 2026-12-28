using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current working directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "rectangle.png");

        // Create a 500x500 bitmap, draw a red rectangle with a 5‑pixel pen, and save as PNG
        using (Bitmap bitmap = new Bitmap(500, 500))
        {
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Optional: fill background with white for visibility
                graphics.Clear(Color.White);

                using (Pen pen = new Pen(Color.Red, 5))
                {
                    // Draw rectangle that fits the bitmap bounds
                    graphics.DrawRectangle(pen, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Save the image as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }
        }

        Console.WriteLine($"Image successfully saved to: {outputFile}");
    }
}
