using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Define file names relative to the current directory
        string bmpPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.bmp");
        string gifPath = Path.Combine(Directory.GetCurrentDirectory(), "result.gif");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple BMP image to work with
            // ------------------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (Bitmap bmp = new Bitmap(width, height))
            {
                // Fill the bitmap with a light gray background
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.LightGray);
                }

                // Save the bitmap as BMP
                bmp.Save(bmpPath, ImageFormat.Bmp);
                Console.WriteLine($"Created BMP image at: {bmpPath}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the BMP image, apply transformations, draw a line
            // ------------------------------------------------------------
            using (Bitmap loadedBmp = (Bitmap)Image.FromFile(bmpPath))
            {
                using (Graphics graphics = Graphics.FromImage(loadedBmp))
                {
                    // Set high quality rendering (optional)
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Apply coordinate transformations:
                    // 1. Translate origin to (50,50)
                    // 2. Rotate 45 degrees around the new origin
                    // 3. Scale by 1.5 on both axes
                    graphics.TranslateTransform(50f, 50f);
                    graphics.RotateTransform(45f);
                    graphics.ScaleTransform(1.5f, 1.5f);

                    // Draw a red line from (0,0) to (100,0) – it will be transformed
                    using (Pen redPen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawLine(redPen, 0f, 0f, 100f, 0f);
                    }

                    // ------------------------------------------------------------
                    // Step 3: Save the modified image as GIF
                    // ------------------------------------------------------------
                    loadedBmp.Save(gifPath, ImageFormat.Gif);
                    Console.WriteLine($"Saved transformed image as GIF at: {gifPath}");
                }
            }

            // Verify that the GIF file exists and has non‑zero size
            FileInfo resultInfo = new FileInfo(gifPath);
            if (!resultInfo.Exists || resultInfo.Length == 0)
            {
                Console.Error.WriteLine("Error: GIF file was not created correctly.");
                return 1;
            }

            Console.WriteLine("Operation completed successfully.");
            return 0;
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with error code
            Console.Error.WriteLine($"Unhandled exception: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
