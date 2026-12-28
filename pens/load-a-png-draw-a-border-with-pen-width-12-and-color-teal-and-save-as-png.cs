using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Prepare paths relative to the current working directory
        string baseDir = Directory.GetCurrentDirectory();
        string outputDir = Path.Combine(baseDir, "output");
        Directory.CreateDirectory(outputDir);

        string inputPath = Path.Combine(outputDir, "input.png");
        string outputPath = Path.Combine(outputDir, "bordered.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source PNG image (200x200, light gray)
            // -----------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightGray);
                }

                sourceBitmap.Save(inputPath, ImageFormat.Png);
                Console.WriteLine($"Created source image: {inputPath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the PNG, draw a teal border (width 12), and save it
            // -----------------------------------------------------------------
            using (Bitmap image = new Bitmap(inputPath))
            {
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    // Create a teal pen with a width of 12 pixels
                    using (Pen borderPen = new Pen(Color.Teal, 12f))
                    {
                        // Adjust rectangle so the full pen width is visible inside the image
                        float halfWidth = borderPen.Width / 2f;
                        RectangleF borderRect = new RectangleF(
                            halfWidth,
                            halfWidth,
                            image.Width - borderPen.Width,
                            image.Height - borderPen.Width);

                        graphics.DrawRectangle(borderPen, borderRect.X, borderRect.Y, borderRect.Width, borderRect.Height);
                    }
                }

                // Save the modified image as PNG
                image.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Saved image with border: {outputPath}");
            }

            // Verify that the output file exists and report its size
            FileInfo info = new FileInfo(outputPath);
            Console.WriteLine($"Output file size: {info.Length} bytes");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report it clearly
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1; // indicate failure
        }
    }
}
