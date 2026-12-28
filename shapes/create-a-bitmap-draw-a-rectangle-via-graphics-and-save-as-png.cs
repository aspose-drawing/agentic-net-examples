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
            // Define image dimensions
            const int imageWidth = 200;
            const int imageHeight = 100;

            // Create a bitmap and obtain a Graphics object from it
            using (var bitmap = new Bitmap(imageWidth, imageHeight))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background with white
                graphics.Clear(Color.White);

                // Create a blue pen with a thickness of 3 pixels
                using (var pen = new Pen(Color.Blue, 3))
                {
                    // Define a rectangle that leaves a margin around the edges
                    var rect = new Rectangle(20, 20, imageWidth - 40, imageHeight - 40);

                    // Draw the rectangle
                    graphics.DrawRectangle(pen, rect);
                }

                // Determine a safe relative output path
                string outputFileName = "rectangle.png";
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
