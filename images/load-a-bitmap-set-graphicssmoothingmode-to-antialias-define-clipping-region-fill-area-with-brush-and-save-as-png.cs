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
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source bitmap and save it to disk.
        // -----------------------------------------------------------------
        using (var sourceBitmap = new Bitmap(200, 200))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background with a light gray color
                g.Clear(Color.FromArgb(255, 200, 200, 200));
            }

            // Save the bitmap as BMP (any format works for the subsequent load)
            sourceBitmap.Save(inputPath, ImageFormat.Bmp);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the bitmap, configure graphics, apply clipping,
        //         fill with a brush, and save as PNG.
        // -----------------------------------------------------------------
        // Load the bitmap from the file we just created
        using (var bitmap = new Bitmap(inputPath))
        {
            // Obtain a Graphics object for drawing on the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Enable anti‑aliasing for smoother rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Define a circular clipping region (centered in the image)
                using (var clipPath = new GraphicsPath())
                {
                    // Add an ellipse that fits inside a 100x100 rectangle at (50,50)
                    clipPath.AddEllipse(50, 50, 100, 100);
                    using (var clipRegion = new Region(clipPath))
                    {
                        graphics.Clip = clipRegion;

                        // Fill the entire bitmap with a semi‑transparent red brush.
                        // The clipping region will restrict the actual painted area.
                        using (var brush = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                        {
                            graphics.FillRectangle(brush, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                        }
                    }
                }
            }

            // Save the modified bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Processing complete. Output saved to: {outputPath}");
    }
}
