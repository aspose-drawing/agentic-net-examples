using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative paths for the sample JPEG and the resulting PNG.
        string outputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output");
        string jpegPath = Path.Combine(outputDir, "sample.jpg");
        string pngPath = Path.Combine(outputDir, "result.png");

        try
        {
            // Ensure the output directory exists.
            Directory.CreateDirectory(outputDir);

            // -----------------------------------------------------------------
            // Step 1: Create a simple JPEG image to work with.
            // -----------------------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bitmap))
            {
                // Fill background with white.
                g.Clear(Color.White);

                // Draw a light gray rectangle as a visual cue.
                using (var brush = new SolidBrush(Color.LightGray))
                {
                    g.FillRectangle(brush, 20, 20, width - 40, height - 40);
                }

                // Save the bitmap as a JPEG file.
                bitmap.Save(jpegPath, ImageFormat.Jpeg);
            }

            Console.WriteLine($"Sample JPEG created at: {jpegPath}");

            // -----------------------------------------------------------------
            // Step 2: Load the JPEG, draw a thick violet line, and save as PNG.
            // -----------------------------------------------------------------
            using (var image = Image.FromFile(jpegPath))
            using (var graphics = Graphics.FromImage(image))
            using (var pen = new Pen(Color.Violet, 11))
            {
                // Draw a diagonal line across the image.
                graphics.DrawLine(pen, 10, 10, width - 10, height - 10);

                // Save the modified image as PNG.
                image.Save(pngPath, ImageFormat.Png);
            }

            Console.WriteLine($"PNG with violet line saved at: {pngPath}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
