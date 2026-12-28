using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 250;
        const int height = 250;
        const string outputPath = "navy_line.png";

        try
        {
            // Ensure the output directory exists (current directory is fine)
            string fullPath = Path.GetFullPath(outputPath);

            // Create a bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white for visibility
                    graphics.Clear(Color.White);

                    // Create a navy pen with width 2
                    using (var pen = new Pen(Color.Navy, 2))
                    {
                        // Draw a diagonal line from top‑left to bottom‑right
                        graphics.DrawLine(pen, 0, 0, width - 1, height - 1);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(fullPath, ImageFormat.Png);
                Console.WriteLine($"Image saved to: {fullPath}");
            }

            // Verify that the file was created and has the expected dimensions
            if (!File.Exists(outputPath))
                throw new FileNotFoundException("The output file was not created.", outputPath);

            using (var verifyBitmap = new Bitmap(outputPath))
            {
                if (verifyBitmap.Width != width || verifyBitmap.Height != height)
                    throw new InvalidOperationException($"Saved image dimensions are {verifyBitmap.Width}x{verifyBitmap.Height}, expected {width}x{height}.");
                Console.WriteLine("Verification succeeded: image dimensions are correct.");
            }

            return 0; // success
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1; // indicate failure
        }
    }
}
