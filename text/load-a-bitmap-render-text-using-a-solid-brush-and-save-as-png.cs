using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Define file names in the current working directory
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.bmp");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple bitmap and save it as a BMP file.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(300, 150))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with a light gray color
                    graphics.Clear(Color.LightGray);
                }

                // Save the bitmap as BMP – this file will be loaded in the next step
                bitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, render text, and save as PNG.
            // -----------------------------------------------------------------
            using (var loadedBitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(loadedBitmap))
                {
                    // Create a solid brush for the text color
                    using (var textBrush = new SolidBrush(Color.Blue))
                    {
                        // Define a font (Arial, 24pt). Font implements IDisposable.
                        using (var font = new Font("Arial", 24))
                        {
                            // Draw the string onto the image
                            graphics.DrawString(
                                "Hello Aspose!",
                                font,
                                textBrush,
                                new PointF(10, 50));
                        }
                    }
                }

                // Save the modified image as PNG
                loadedBitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Successfully created PNG image at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow exceptions
            Console.Error.WriteLine("An error occurred while processing the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
