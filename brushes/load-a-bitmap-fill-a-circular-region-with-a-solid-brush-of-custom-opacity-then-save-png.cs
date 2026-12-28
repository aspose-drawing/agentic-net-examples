using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.png");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        const int width = 200;
        const int height = 200;

        try
        {
            // -------------------------------------------------
            // Step 1: Create a simple source bitmap and save it
            // -------------------------------------------------
            using (var sourceBitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with a light gray color
                    g.Clear(Color.LightGray);
                }

                // Save the source image (PNG format)
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
            }

            // -------------------------------------------------
            // Step 2: Load the bitmap from the file we just created
            // -------------------------------------------------
            using (var bitmap = new Bitmap(sourcePath))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Define a circular region (ellipse) centered in the image
                    float radius = 80f;
                    float centerX = width / 2f;
                    float centerY = height / 2f;
                    var ellipseRect = new RectangleF(
                        centerX - radius,
                        centerY - radius,
                        radius * 2,
                        radius * 2);

                    // Create a semi‑transparent blue brush (50% opacity)
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        // Fill the ellipse with the brush
                        graphics.FillEllipse(brush, ellipseRect);
                    }
                }

                // -------------------------------------------------
                // Step 3: Save the modified bitmap as PNG
                // -------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Successfully created '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
