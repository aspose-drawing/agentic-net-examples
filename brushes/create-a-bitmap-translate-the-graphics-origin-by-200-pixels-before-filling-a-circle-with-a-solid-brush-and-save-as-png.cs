using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Output file path in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "translated_circle.png");

        try
        {
            // Create a 400x400 bitmap
            using (var bitmap = new Bitmap(400, 400))
            {
                // Fill the background with white
                using (var bgBrush = new SolidBrush(Color.White))
                using (var gBackground = Graphics.FromImage(bitmap))
                {
                    gBackground.FillRectangle(bgBrush, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Draw the translated circle
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.TranslateTransform(200f, 200f);
                    using (var redBrush = new SolidBrush(Color.Red))
                    {
                        graphics.FillEllipse(redBrush, -50f, -50f, 100f, 100f);
                    }
                }

                // Save as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
