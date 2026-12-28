using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define relative file names
        const string inputFile = "input.bmp";
        const string outputFile = "output.png";

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple source bitmap (200x200) with a solid background
            // ------------------------------------------------------------
            const int srcWidth = 200;
            const int srcHeight = 200;

            using (var sourceBitmap = new Bitmap(srcWidth, srcHeight))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with light gray
                    using (var brush = new SolidBrush(Color.LightGray))
                    {
                        g.FillRectangle(brush, new Rectangle(0, 0, srcWidth, srcHeight));
                    }
                }

                // Save the bitmap so we can load it later (demonstrates loading)
                sourceBitmap.Save(inputFile, ImageFormat.Bmp);
                Console.WriteLine($"Created source image \"{inputFile}\" ({srcWidth}x{srcHeight}).");
            }

            // ------------------------------------------------------------
            // 2. Load the bitmap, apply coordinate transformations, draw an ellipse
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(inputFile))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Set high quality rendering (optional but nice)
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Apply a series of transformations:
                    //   - Translate the origin to (50,50)
                    //   - Rotate 30 degrees around the new origin
                    //   - Scale X by 1.5 and Y by 1.0 (non‑uniform scaling)
                    graphics.TranslateTransform(50f, 50f);
                    graphics.RotateTransform(30f);
                    graphics.ScaleTransform(1.5f, 1.0f);

                    // Create a red pen for the ellipse outline
                    using (var pen = new Pen(Color.Red, 3f))
                    {
                        // Draw an ellipse in the transformed coordinate space.
                        // The rectangle (0,0,100,50) is defined before the transforms.
                        graphics.DrawEllipse(pen, new Rectangle(0, 0, 100, 50));
                    }

                    // Reset transformations (optional, not required before saving)
                    graphics.ResetTransform();
                }

                // ------------------------------------------------------------
                // 3. Save the modified bitmap as PNG
                // ------------------------------------------------------------
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Transformed image saved as \"{outputFile}\".");
            }
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow them
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex);
        }
    }
}
