using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define file names in the current directory.
        string inputPath = Path.Combine(Environment.CurrentDirectory, "sample_input.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source image (white background, 200x200).
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the source image as BMP (any format works for loading later).
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the existing image, draw a magenta arc, and save as PNG.
            // -----------------------------------------------------------------
            using (var image = (Bitmap)Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define the rectangle that bounds the ellipse for the arc.
                    // Leaving a margin of 20 pixels on each side.
                    var arcRect = new RectangleF(20, 20, image.Width - 40, image.Height - 40);

                    // Create a magenta pen with a reasonable thickness.
                    using (var pen = new Pen(Color.Magenta, 3))
                    {
                        // Draw an arc starting at 0 degrees and sweeping 200 degrees clockwise.
                        graphics.DrawArc(pen, arcRect, 0f, 200f);
                    }
                }

                // Save the modified image as PNG.
                image.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Arc drawn successfully. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
