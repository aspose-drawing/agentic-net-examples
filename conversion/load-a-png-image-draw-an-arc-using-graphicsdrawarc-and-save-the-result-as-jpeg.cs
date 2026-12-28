using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.jpg");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple PNG image to work with
            // ------------------------------------------------------------
            using (var bmp = new Bitmap(200, 200))
            {
                // Fill the bitmap with a light gray background
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                }

                // Save as PNG
                bmp.Save(inputPath, ImageFormat.Png);
            }

            // Verify that the input file was created
            if (!File.Exists(inputPath))
                throw new FileNotFoundException("Failed to create the input PNG image.", inputPath);

            // ------------------------------------------------------------
            // Step 2: Load the PNG image, draw an arc, and save as JPEG
            // ------------------------------------------------------------
            using (var sourceImage = new Bitmap(inputPath))
            {
                // Create a Graphics object for drawing on the bitmap
                using (var graphics = Graphics.FromImage(sourceImage))
                {
                    // Define the rectangle that bounds the ellipse for the arc
                    var arcRect = new RectangleF(20, 20, 160, 160);
                    float startAngle = 0f;      // degrees
                    float sweepAngle = 270f;    // degrees

                    // Draw the arc using a blue pen
                    graphics.DrawArc(Pens.Blue, arcRect, startAngle, sweepAngle);
                }

                // Save the modified image as JPEG
                sourceImage.Save(outputPath, ImageFormat.Jpeg);
            }

            // ------------------------------------------------------------
            // Step 3: Verify the output
            // ------------------------------------------------------------
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Arc drawn successfully. Output saved to: {outputPath}");
            }
            else
            {
                throw new InvalidOperationException("The output JPEG file was not created correctly.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
        finally
        {
            // Optional cleanup: remove the temporary input file if desired
            // (Commented out to allow inspection of the generated files)
            // if (File.Exists(inputPath)) File.Delete(inputPath);
        }
    }
}
