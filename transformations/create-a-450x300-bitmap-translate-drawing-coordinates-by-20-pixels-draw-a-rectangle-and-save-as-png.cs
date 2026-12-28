using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Define output file name (relative to the current directory)
            string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "translated_rectangle.png");

            // Create a 450x300 bitmap
            using (Bitmap bitmap = new Bitmap(450, 300))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: fill background with white for visibility
                    graphics.Clear(Color.White);

                    // Translate the drawing origin by 20 pixels in both X and Y directions
                    graphics.TranslateTransform(20f, 20f);

                    // Draw a rectangle using a blue pen
                    using (Pen pen = new Pen(Color.Blue, 2f))
                    {
                        // Rectangle positioned at (0,0) after translation; size 200x100
                        Rectangle rect = new Rectangle(0, 0, 200, 100);
                        graphics.DrawRectangle(pen, rect);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
