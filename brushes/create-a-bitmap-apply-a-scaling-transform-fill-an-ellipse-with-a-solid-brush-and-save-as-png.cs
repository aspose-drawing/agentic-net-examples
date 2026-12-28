using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int originalWidth = 200;
        const int originalHeight = 200;
        const float scaleX = 1.5f;
        const float scaleY = 0.75f;
        const string outputFileName = "scaled_ellipse.png";

        try
        {
            // Create a bitmap that serves as the drawing surface.
            using (var bitmap = new Bitmap(originalWidth, originalHeight))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white for visibility.
                    graphics.Clear(Color.White);

                    // Apply scaling transform.
                    graphics.ScaleTransform(scaleX, scaleY);

                    // Define a semi‑transparent blue brush.
                    using (var brush = new SolidBrush(Color.FromArgb(180, 30, 144, 255)))
                    {
                        // Ellipse parameters in the transformed coordinate space.
                        float ellipseX = 20f;
                        float ellipseY = 30f;
                        float ellipseWidth = 120f;
                        float ellipseHeight = 80f;

                        graphics.FillEllipse(brush, ellipseX, ellipseY, ellipseWidth, ellipseHeight);
                    }
                }

                // Determine a safe relative path for the output file.
                string outputPath = Path.Combine(Environment.CurrentDirectory, outputFileName);

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
