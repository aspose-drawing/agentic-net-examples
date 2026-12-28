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
        try
        {
            // Prepare file paths
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(baseDir, "input.png");
            string outputPath = Path.Combine(baseDir, "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source PNG if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(inputPath))
            {
                using (var sourceBmp = new Bitmap(300, 150))
                {
                    using (var g = Graphics.FromImage(sourceBmp))
                    {
                        // Fill background with a light gray color
                        g.Clear(Color.LightGray);
                    }

                    sourceBmp.Save(inputPath, ImageFormat.Png);
                    Console.WriteLine($"Created sample input image at: {inputPath}");
                }
            }

            // --------------------------------------------------------------
            // Step 2: Load the PNG bitmap, apply a scaling transform, draw text
            // --------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Apply a scaling transform (e.g., 1.5x horizontally, 2x vertically)
                    graphics.ScaleTransform(1.5f, 2.0f);

                    // Prepare drawing resources
                    using (var font = new Font("Arial", 24, FontStyle.Regular, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        // Draw the text at a logical position (will be scaled)
                        graphics.DrawString(
                            "Hello, Aspose!",
                            font,
                            brush,
                            new PointF(10, 10));
                    }
                }

                // --------------------------------------------------------------
                // Step 3: Save the modified bitmap as PNG
                // --------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image saved with transformed text at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
