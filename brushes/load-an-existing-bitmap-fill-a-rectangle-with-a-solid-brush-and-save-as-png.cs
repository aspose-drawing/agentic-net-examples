using System;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPath = "input.bmp";
        const string outputPath = "output.png";

        try
        {
            // -------------------------------------------------
            // Step 1: Create a sample bitmap to act as input.
            // -------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the whole bitmap with a light‑gray background.
                    g.Clear(Color.LightGray);
                }

                // Save the bitmap in BMP format so we can load it later.
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
                Console.WriteLine($"Sample input image saved to '{inputPath}'.");
            }

            // -------------------------------------------------
            // Step 2: Load the existing bitmap from disk.
            // -------------------------------------------------
            using (var loadedImage = Image.FromFile(inputPath))
            {
                // Ensure the loaded image is a Bitmap (required for drawing).
                if (loadedImage is not Bitmap bitmap)
                {
                    throw new InvalidOperationException("Loaded image is not a bitmap.");
                }

                // -------------------------------------------------
                // Step 3: Fill a rectangle on the bitmap.
                // -------------------------------------------------
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define a solid brush (e.g., semi‑transparent blue).
                    using (var brush = new SolidBrush(Color.FromArgb(180, 0, 120, 215)))
                    {
                        // Rectangle positioned at (50,50) with size 100x100.
                        var rect = new Rectangle(50, 50, 100, 100);
                        graphics.FillRectangle(brush, rect);
                    }
                }

                // -------------------------------------------------
                // Step 4: Save the modified bitmap as PNG.
                // -------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Modified image saved as PNG to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors clearly.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
