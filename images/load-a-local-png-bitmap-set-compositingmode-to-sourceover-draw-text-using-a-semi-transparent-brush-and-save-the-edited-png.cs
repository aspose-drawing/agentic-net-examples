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
            // Determine file paths relative to the current working directory
            string currentDir = Directory.GetCurrentDirectory();
            string inputPath = Path.Combine(currentDir, "input.png");
            string outputPath = Path.Combine(currentDir, "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a sample PNG image if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(inputPath))
            {
                using (var sampleBitmap = new Bitmap(400, 200))
                {
                    using (var g = Graphics.FromImage(sampleBitmap))
                    {
                        // Fill background with a light gray color
                        g.Clear(Color.LightGray);
                    }

                    // Save the sample image as PNG
                    sampleBitmap.Save(inputPath, ImageFormat.Png);
                    Console.WriteLine($"Sample input image created at: {inputPath}");
                }
            }

            // -----------------------------------------------------------------
            // Step 2: Load the PNG bitmap, set compositing mode, draw semi‑transparent text.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Explicitly set the compositing mode to SourceOver (default, but set for clarity)
                    graphics.CompositingMode = CompositingMode.SourceOver;

                    // Create a semi‑transparent brush (50% opacity blue)
                    using (var brush = new SolidBrush(Color.FromArgb(128, 0, 0, 255)))
                    {
                        // Define the font to use for drawing
                        using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                        {
                            string text = "Hello Aspose.Drawing!";

                            // Measure the text to centre it within the image
                            SizeF textSize = graphics.MeasureString(text, font);
                            float x = (bitmap.Width - textSize.Width) / 2f;
                            float y = (bitmap.Height - textSize.Height) / 2f;

                            // Draw the text onto the bitmap
                            graphics.DrawString(text, font, brush, x, y);
                        }
                    }
                }

                // -----------------------------------------------------------------
                // Step 3: Save the edited bitmap as a new PNG file.
                // -----------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Edited image saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without silently swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
