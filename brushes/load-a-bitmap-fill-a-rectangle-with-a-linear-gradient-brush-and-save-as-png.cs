using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define working folder (relative to the current directory)
        string workFolder = Path.Combine(Directory.GetCurrentDirectory(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        // Paths for the temporary input bitmap and final PNG output
        string inputPath = Path.Combine(workFolder, "input.bmp");
        string outputPath = Path.Combine(workFolder, "output.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap (white background) and save it.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(300, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                }

                // Save as BMP (any format works as a source)
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap we just created.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                // -----------------------------------------------------------------
                // Step 3: Prepare graphics object for drawing.
                // -----------------------------------------------------------------
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define the rectangle we want to fill with a gradient.
                    var rect = new Rectangle(30, 30, 240, 140);

                    // Create a linear gradient brush (blue to red, horizontal).
                    using (var gradientBrush = new LinearGradientBrush(
                        rect,
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.Horizontal))
                    {
                        // Fill the rectangle.
                        graphics.FillRectangle(gradientBrush, rect);
                    }
                }

                // -----------------------------------------------------------------
                // Step 4: Save the modified bitmap as PNG.
                // -----------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the output file exists.
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Optional cleanup: delete the temporary input file.
            try
            {
                if (File.Exists(inputPath))
                {
                    File.Delete(inputPath);
                }
            }
            catch
            {
                // Ignored – cleanup failure should not crash the program.
            }
        }
    }
}
