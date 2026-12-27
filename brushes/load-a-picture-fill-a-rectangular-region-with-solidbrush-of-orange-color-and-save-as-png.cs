using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define temporary working folder
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        // Paths for the sample input and output images
        string inputPath = Path.Combine(workFolder, "input.bmp");
        string outputPath = Path.Combine(workFolder, "output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source image locally (white background)
        // -----------------------------------------------------------------
        const int srcWidth = 200;
        const int srcHeight = 150;

        using (Bitmap sourceBitmap = new Bitmap(srcWidth, srcHeight))
        {
            // Fill the whole bitmap with a light gray background
            using (Graphics g = Graphics.FromImage(sourceBitmap))
            {
                g.Clear(Color.LightGray);
            }

            // Save the bitmap to a file that we will later load
            sourceBitmap.Save(inputPath, ImageFormat.Bmp);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the picture, fill a rectangular region with orange,
        //         and save the result as PNG.
        // -----------------------------------------------------------------
        using (Bitmap loadedBitmap = new Bitmap(inputPath))
        {
            // Create a graphics object for drawing on the loaded bitmap
            using (Graphics graphics = Graphics.FromImage(loadedBitmap))
            {
                // Define the rectangle to fill
                Rectangle fillRect = new Rectangle(20, 20, 100, 50);

                // Create an orange solid brush
                using (SolidBrush orangeBrush = new SolidBrush(Color.Orange))
                {
                    // Fill the rectangle
                    graphics.FillRectangle(orangeBrush, fillRect);
                }
            }

            // Save the modified image as PNG
            loadedBitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Input image created at: {inputPath}");
        Console.WriteLine($"Output image with orange rectangle saved at: {outputPath}");
    }
}
