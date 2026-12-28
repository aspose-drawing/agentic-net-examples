using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "output.jpg");

        try
        {
            // Create a new bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background with a light gray color
                    graphics.Clear(Color.LightGray);

                    // Define a rectangle area
                    var rect = new Rectangle(20, 20, width - 40, height - 40);

                    // Fill the rectangle with a solid blue brush
                    using (var fillBrush = new SolidBrush(Color.Blue))
                    {
                        graphics.FillRectangle(fillBrush, rect);
                    }

                    // Draw the rectangle border with a dark green pen
                    using (var borderPen = new Pen(Color.DarkGreen, 2))
                    {
                        graphics.DrawRectangle(borderPen, rect);
                    }

                    // Draw diagonal red lines across the rectangle
                    using (var linePen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawLine(linePen, rect.Left, rect.Top, rect.Right, rect.Bottom);
                        graphics.DrawLine(linePen, rect.Left, rect.Bottom, rect.Right, rect.Top);
                    }
                }

                // Save the bitmap as JPEG
                bitmap.Save(outputFile, ImageFormat.Jpeg);
            }

            // Verify that the file was created and can be loaded
            if (File.Exists(outputFile))
            {
                using (var resultImage = (Bitmap)Image.FromFile(outputFile))
                {
                    Console.WriteLine($"Image saved successfully: {outputFile}");
                    Console.WriteLine($"Dimensions: {resultImage.Width}x{resultImage.Height}");
                    Console.WriteLine($"Pixel format: {resultImage.PixelFormat}");
                }
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output JPEG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
