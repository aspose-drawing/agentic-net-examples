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
        string outputFile = Path.Combine(Environment.CurrentDirectory, "rectangle.png");

        try
        {
            // Create a 200x200 pixel bitmap
            using (var bitmap = new Bitmap(200, 200))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Define the rectangle area
                    var rect = new Rectangle(20, 20, 160, 160);

                    // Fill the rectangle with a solid brush
                    using (var fillBrush = new SolidBrush(Color.FromArgb(255, 0, 120, 215))) // a blue shade
                    {
                        graphics.FillRectangle(fillBrush, rect);
                    }

                    // Draw the rectangle border with a pen
                    using (var borderPen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawRectangle(borderPen, rect);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow exceptions silently
            Console.Error.WriteLine("An error occurred while creating or saving the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
