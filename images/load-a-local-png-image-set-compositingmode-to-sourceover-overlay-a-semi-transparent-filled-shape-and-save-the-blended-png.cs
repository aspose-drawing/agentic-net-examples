using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define a working folder relative to the current directory
        string workFolder = Path.Combine(Directory.GetCurrentDirectory(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        // Paths for the source and result images
        string sourcePath = Path.Combine(workFolder, "base.png");
        string resultPath = Path.Combine(workFolder, "blended.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple source PNG image (200x200, light blue)
            // ------------------------------------------------------------
            using (var baseBitmap = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(baseBitmap))
                {
                    g.Clear(Color.LightBlue);
                }

                // Save the source image
                baseBitmap.Save(sourcePath, ImageFormat.Png);
                Console.WriteLine($"Source image created at: {sourcePath}");
            }

            // ------------------------------------------------------------
            // 2. Load the PNG, set CompositingMode, overlay a shape, save
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(sourcePath))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Explicitly set compositing mode to SourceOver (default, but set for demo)
                    graphics.CompositingMode = CompositingMode.SourceOver;

                    // Define a semi‑transparent red brush (alpha = 128 out of 255)
                    using (SolidBrush semiTransparentRed = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                    {
                        // Draw a filled ellipse covering the centre of the image
                        Rectangle ellipseRect = new Rectangle(50, 50, 100, 100);
                        graphics.FillEllipse(semiTransparentRed, ellipseRect);
                    }
                }

                // Save the blended image
                bitmap.Save(resultPath, ImageFormat.Png);
                Console.WriteLine($"Blended image saved at: {resultPath}");
            }

            // ------------------------------------------------------------
            // 3. Verify the result
            // ------------------------------------------------------------
            if (File.Exists(resultPath))
            {
                using (var resultImg = new Bitmap(resultPath))
                {
                    Console.WriteLine($"Result image size: {resultImg.Width}x{resultImg.Height}");
                }
            }
            else
            {
                Console.Error.WriteLine("Result image was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors – do not swallow them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
