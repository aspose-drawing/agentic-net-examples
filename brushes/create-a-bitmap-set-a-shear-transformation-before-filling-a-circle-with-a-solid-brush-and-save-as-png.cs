using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sheared_circle.png");

        // Parameters for the image
        const int width = 400;
        const int height = 300;
        const float shearX = 0.5f; // shear factor in X direction
        const float shearY = 0.0f; // no shear in Y direction
        const int circleDiameter = 200;

        try
        {
            // Create a bitmap with 32‑bpp ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Set up a shear transformation
                    var shearMatrix = new Matrix();
                    shearMatrix.Shear(shearX, shearY);
                    graphics.Transform = shearMatrix;

                    // Create a solid brush (e.g., semi‑transparent blue)
                    using (var brush = new SolidBrush(Color.FromArgb(180, 30, 144, 255)))
                    {
                        // Define the bounding rectangle for the circle (centered)
                        float ellipseX = (width - circleDiameter) / 2f;
                        float ellipseY = (height - circleDiameter) / 2f;
                        var rect = new RectangleF(ellipseX, ellipseY, circleDiameter, circleDiameter);

                        // Fill the ellipse with the brush
                        graphics.FillEllipse(brush, rect);
                    }

                    // Reset transformation before saving (not strictly required but clean)
                    graphics.ResetTransform();

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
                // Optionally, report image dimensions
                using (var resultImage = new Bitmap(outputPath))
                {
                    Console.WriteLine($"Saved image size: {resultImage.Width}x{resultImage.Height} pixels");
                }
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero code
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
