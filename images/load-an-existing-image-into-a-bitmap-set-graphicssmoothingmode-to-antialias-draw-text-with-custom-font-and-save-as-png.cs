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
        // Define relative file names in the current working directory.
        string inputPath = Path.Combine(Environment.CurrentDirectory, "sample_input.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source image that we will later load.
        // -----------------------------------------------------------------
        try
        {
            using (var sourceBitmap = new Bitmap(300, 200))
            {
                using (var srcGraphics = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the background with a light colour.
                    srcGraphics.Clear(Color.LightBlue);
                }

                // Save as BMP – a format that Bitmap can read without extra dependencies.
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
                Console.WriteLine($"Sample input image created at: {inputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create the sample input image: {ex.Message}");
            return;
        }

        // -----------------------------------------------------------------
        // Step 2: Load the image, configure graphics, draw text, and save as PNG.
        // -----------------------------------------------------------------
        try
        {
            using (var bitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable anti‑aliasing for smoother rendering.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define a custom font.
                    using (var font = new Font("Arial", 24f, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Hello Aspose!";
                        var textLocation = new PointF(10f, 10f);

                        // Use a solid brush for the text colour.
                        using (var brush = new SolidBrush(Color.DarkBlue))
                        {
                            graphics.DrawString(text, font, brush, textLocation);
                        }
                    }
                }

                // Save the modified image as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Modified image saved as PNG at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}
