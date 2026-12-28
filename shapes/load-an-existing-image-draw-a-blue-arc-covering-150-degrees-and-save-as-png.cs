using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define file names in the current directory (no absolute paths)
        string inputPath = Path.Combine(Environment.CurrentDirectory, "sample_input.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "arc_output.png");

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple input image (white background)
            // -------------------------------------------------
            using (var bitmap = new Bitmap(200, 200))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the whole bitmap with white
                    graphics.Clear(Color.White);
                }

                // Save the bitmap as BMP (any format works for loading later)
                bitmap.Save(inputPath, ImageFormat.Bmp);
                Console.WriteLine($"Sample input image created at: {inputPath}");
            }

            // -------------------------------------------------
            // Step 2: Load the existing image, draw a blue arc, and save as PNG
            // -------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Define the ellipse bounds for the arc
                    var arcRect = new RectangleF(20, 20, 160, 160);

                    // Draw a blue arc covering 150 degrees, starting at 0 degrees
                    graphics.DrawArc(Pens.Blue, arcRect, 0f, 150f);
                }

                // Save the modified image as PNG
                image.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Arc image saved as PNG at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
