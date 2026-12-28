using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main(string[] args)
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        try
        {
            // Create a 450x300 bitmap
            using (Bitmap bitmap = new Bitmap(450, 300))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white for visibility
                    graphics.Clear(Color.White);

                    // Translate all subsequent drawing operations by (30,30) pixels
                    graphics.TranslateTransform(30f, 30f);

                    // Draw a rectangle using a blue pen
                    Rectangle rect = new Rectangle(0, 0, 200, 100);
                    graphics.DrawRectangle(Pens.Blue, rect);
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Report the exception and exit with error code
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
