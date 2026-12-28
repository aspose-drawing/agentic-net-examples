using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Determine file paths relative to the current working directory.
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.png");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source PNG image if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(inputPath))
            {
                using (Bitmap sourceBitmap = new Bitmap(300, 200))
                {
                    using (Graphics g = Graphics.FromImage(sourceBitmap))
                    {
                        // Fill the background with a light gray color.
                        g.Clear(Color.LightGray);
                    }

                    // Save the bitmap as PNG.
                    sourceBitmap.Save(inputPath, ImageFormat.Png);
                }

                Console.WriteLine($"Created sample input image at: {inputPath}");
            }
            else
            {
                Console.WriteLine($"Sample input image already exists at: {inputPath}");
            }

            // -----------------------------------------------------------------
            // Step 2: Load the existing PNG, overlay an ellipse with a linear gradient,
            //         and save the result as a new PNG.
            // -----------------------------------------------------------------
            using (Bitmap bitmap = (Bitmap)Image.FromFile(inputPath))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Define the bounding rectangle for the ellipse.
                    RectangleF ellipseBounds = new RectangleF(50f, 30f, 200f, 140f);

                    // Create a linear gradient brush that transitions from red to blue.
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        ellipseBounds,
                        Color.Red,
                        Color.Blue,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the ellipse with the gradient brush.
                        graphics.FillEllipse(gradientBrush, ellipseBounds);
                    }
                }

                // Save the modified image.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // Step 3: Verify that the output file was created successfully.
            // -----------------------------------------------------------------
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Successfully saved output image with ellipse at: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output image.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
