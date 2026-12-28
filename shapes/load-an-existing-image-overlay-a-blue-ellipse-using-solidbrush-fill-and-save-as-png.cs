using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file paths in the current working directory
        string inputPath = Path.Combine(Environment.CurrentDirectory, "sample_input.png");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source image (white background) and save it.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the whole bitmap with white
                    g.Clear(Color.White);
                }

                // Save the source image as PNG
                sourceBitmap.Save(inputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the existing image, draw a blue filled ellipse, and save.
            // -----------------------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define the ellipse bounds
                    var ellipseRect = new RectangleF(20f, 20f, 160f, 120f);

                    // Create a solid blue brush and fill the ellipse
                    using (var blueBrush = new SolidBrush(Color.Blue))
                    {
                        graphics.FillEllipse(blueBrush, ellipseRect);
                    }
                }

                // Save the modified image as PNG
                image.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine("Ellipse overlay completed successfully.");
            Console.WriteLine($"Input image:  {inputPath}");
            Console.WriteLine($"Output image: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them silently.
            Console.Error.WriteLine("An error occurred during processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
