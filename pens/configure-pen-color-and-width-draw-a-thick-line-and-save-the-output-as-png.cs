using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int imageWidth = 400;
        const int imageHeight = 300;
        const string outputFileName = "output.png";

        try
        {
            // Create a bitmap that will serve as the canvas.
            using (var bitmap = new Bitmap(imageWidth, imageHeight))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white.
                    graphics.Clear(Color.White);

                    // Configure a thick blue pen (color and width).
                    using (var pen = new Pen(Color.Blue, 10))
                    {
                        // Enable high-quality rendering (optional).
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;

                        // Draw a diagonal line across the image.
                        graphics.DrawLine(pen, 10, 10, imageWidth - 10, imageHeight - 10);
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputFileName, ImageFormat.Png);
            }

            // Verify that the file was created and report its size.
            if (File.Exists(outputFileName))
            {
                var fileInfo = new FileInfo(outputFileName);
                Console.WriteLine($"Image saved successfully: {outputFileName}");
                Console.WriteLine($"File size: {fileInfo.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
