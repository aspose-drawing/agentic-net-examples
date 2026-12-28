using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string inputFile = Path.Combine(Environment.CurrentDirectory, "sample_input.png");
        string outputFile = Path.Combine(Environment.CurrentDirectory, "sample_output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple sample PNG image to work with.
            // ------------------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bmp = new Bitmap(width, height))
            {
                // Fill the bitmap with a light gray background
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                }

                // Save the generated image so we can load it later
                bmp.Save(inputFile, ImageFormat.Png);
                Console.WriteLine($"Sample input image created at: {inputFile}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the PNG, draw a maroon border, and save it.
            // ------------------------------------------------------------
            using (var image = Image.FromFile(inputFile))
            {
                // Ensure the loaded image is a bitmap (required for drawing)
                if (image is not Bitmap bitmap)
                {
                    throw new InvalidOperationException("Loaded image is not a bitmap.");
                }

                // Create a graphics object for drawing on the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Create a maroon pen with a width of 5 pixels
                    using (var pen = new Pen(Color.Maroon, 5f))
                    {
                        // Adjust the rectangle so the full pen width is visible inside the image bounds
                        int inset = (int)Math.Ceiling(pen.Width / 2f);
                        var rect = new Rectangle(
                            inset,
                            inset,
                            bitmap.Width - (int)pen.Width,
                            bitmap.Height - (int)pen.Width);

                        graphics.DrawRectangle(pen, rect);
                    }
                }

                // Save the modified bitmap as a new PNG file
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Output image with border saved at: {outputFile}");
            }

            // ------------------------------------------------------------
            // Step 3: Verify the output file exists and report its size.
            // ------------------------------------------------------------
            if (File.Exists(outputFile))
            {
                var fileInfo = new FileInfo(outputFile);
                Console.WriteLine($"Verification succeeded: output file size = {fileInfo.Length} bytes.");
            }
            else
            {
                Console.Error.WriteLine("Verification failed: output file was not created.");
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
