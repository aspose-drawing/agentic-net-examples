using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.bmp");
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source image (200x200, light blue background)
        // -----------------------------------------------------------------
        using (Bitmap sourceBitmap = new Bitmap(200, 200))
        {
            using (Graphics g = Graphics.FromImage(sourceBitmap))
            {
                // Fill the whole bitmap with a light blue color
                g.Clear(Color.LightBlue);
            }

            // Save the source bitmap to a BMP file
            sourceBitmap.Save(inputFile, ImageFormat.Bmp);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the created image, fill a rectangle with lime green,
        //         and save the result as PNG.
        // -----------------------------------------------------------------
        using (Bitmap loadedBitmap = (Bitmap)Image.FromFile(inputFile))
        {
            using (Graphics graphics = Graphics.FromImage(loadedBitmap))
            {
                // Define the rectangle area to fill
                Rectangle fillRect = new Rectangle(50, 50, 100, 100);

                // Fill the rectangle with a solid lime brush
                using (SolidBrush limeBrush = new SolidBrush(Color.Lime))
                {
                    graphics.FillRectangle(limeBrush, fillRect);
                }
            }

            // Save the modified image as PNG
            loadedBitmap.Save(outputFile, ImageFormat.Png);
        }

        Console.WriteLine($"Input image created at: {inputFile}");
        Console.WriteLine($"Output image with lime rectangle saved at: {outputFile}");
    }
}
