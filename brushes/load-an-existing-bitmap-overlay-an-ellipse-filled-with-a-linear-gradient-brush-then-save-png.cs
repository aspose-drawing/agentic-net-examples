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
        // Define file names (relative to the current directory)
        string baseImagePath = Path.Combine(Environment.CurrentDirectory, "base.bmp");
        string resultImagePath = Path.Combine(Environment.CurrentDirectory, "result.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple base bitmap (400x300) with a solid background.
            // ------------------------------------------------------------
            using (var baseBitmap = new Bitmap(400, 300))
            {
                using (var g = Graphics.FromImage(baseBitmap))
                {
                    // Fill the whole bitmap with LightGray.
                    using (var backgroundBrush = new SolidBrush(Color.LightGray))
                    {
                        g.FillRectangle(backgroundBrush, 0, 0, baseBitmap.Width, baseBitmap.Height);
                    }
                }

                // Save the base bitmap so we can load it later.
                baseBitmap.Save(baseImagePath, ImageFormat.Bmp);
            }

            // ------------------------------------------------------------
            // 2. Load the existing bitmap.
            // ------------------------------------------------------------
            using (var bitmap = new Bitmap(baseImagePath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve text rendering quality (not required for this task)
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // ------------------------------------------------------------
                    // 3. Define the ellipse bounds.
                    // ------------------------------------------------------------
                    var ellipseRect = new RectangleF(
                        bitmap.Width * 0.1f,   // X
                        bitmap.Height * 0.2f,  // Y
                        bitmap.Width * 0.8f,   // Width
                        bitmap.Height * 0.6f   // Height
                    );

                    // ------------------------------------------------------------
                    // 4. Create a linear gradient brush (Blue → Red, horizontal).
                    // ------------------------------------------------------------
                    using (var gradientBrush = new LinearGradientBrush(
                        ellipseRect,
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.Horizontal))
                    {
                        // ------------------------------------------------------------
                        // 5. Fill the ellipse with the gradient brush.
                        // ------------------------------------------------------------
                        graphics.FillEllipse(gradientBrush, ellipseRect);
                    }
                }

                // ------------------------------------------------------------
                // 6. Save the modified bitmap as PNG.
                // ------------------------------------------------------------
                bitmap.Save(resultImagePath, ImageFormat.Png);
            }

            Console.WriteLine("Image processing completed successfully.");
            Console.WriteLine($"Base image:   {baseImagePath}");
            Console.WriteLine($"Result image: {resultImagePath}");
        }
        catch (Exception ex)
        {
            // Report any error – do not swallow it.
            Console.Error.WriteLine("An error occurred during image processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
