using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define a working folder relative to the executable location.
        string workFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output");
        Directory.CreateDirectory(workFolder);

        // Paths for the sample input image and the final output image.
        string inputPath = Path.Combine(workFolder, "sample_input.png");
        string outputPath = Path.Combine(workFolder, "sample_output.png");

        try
        {
            // -----------------------------------------------------------------
            // 1. Create a simple sample PNG image (200x200, light gray background)
            // -----------------------------------------------------------------
            using (var bmp = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                }

                // Save the generated image as PNG.
                bmp.Save(inputPath, ImageFormat.Png);
                Console.WriteLine($"Sample input image created at: {inputPath}");
            }

            // -----------------------------------------------------------------
            // 2. Load the PNG, draw a navy border (width = 4), and save it.
            // -----------------------------------------------------------------
            using (var image = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Create a navy pen with a width of 4 pixels.
                    using (var navyPen = new Pen(Color.Navy, 4))
                    {
                        // Adjust the rectangle so the full pen width is visible inside the image.
                        // The pen draws centered on the rectangle edge, so we inset by half the width.
                        float inset = navyPen.Width / 2f;
                        var rect = new RectangleF(
                            inset,
                            inset,
                            image.Width - navyPen.Width,
                            image.Height - navyPen.Width);

                        graphics.DrawRectangle(navyPen, Rectangle.Round(rect));
                    }
                }

                // Save the modified image.
                image.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image with navy border saved at: {outputPath}");
            }

            // Verify that the output file exists and report its size.
            if (File.Exists(outputPath))
            {
                long size = new FileInfo(outputPath).Length;
                Console.WriteLine($"Output file size: {size} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
