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
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        // -----------------------------------------------------------------
        // Step 1: Create a simple source PNG image to work with.
        // -----------------------------------------------------------------
        const int srcWidth = 200;
        const int srcHeight = 200;

        using (var srcBitmap = new Bitmap(srcWidth, srcHeight))
        using (var srcGraphics = Graphics.FromImage(srcBitmap))
        {
            // Fill background
            srcGraphics.Clear(Color.LightGray);

            // Draw a filled ellipse for visual reference
            using (var brush = new SolidBrush(Color.CornflowerBlue))
            {
                srcGraphics.FillEllipse(brush, 20, 20, srcWidth - 40, srcHeight - 40);
            }

            // Save the source image
            srcBitmap.Save(inputPath, ImageFormat.Png);
            Console.WriteLine($"Created source image: {inputPath}");
        }

        // -----------------------------------------------------------------
        // Step 2: Load the PNG, define a rectangle path, apply horizontal shear,
        // and draw the transformed rectangle onto the image.
        // -----------------------------------------------------------------
        try
        {
            using (var bitmap = (Bitmap)Image.FromFile(inputPath))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.Red, 3))
            using (var path = new GraphicsPath())
            using (var shearMatrix = new Matrix())
            {
                // Define a rectangle path (centered)
                Rectangle rect = new Rectangle(50, 50, 100, 100);
                path.AddRectangle(rect);

                // Apply horizontal shear (e.g., shear factor 0.5)
                float shearFactor = 0.5f; // 0 = no shear, positive = rightward shear
                shearMatrix.Shear(shearFactor, 0f);
                graphics.Transform = shearMatrix; // Set the transformation matrix

                // Draw the transformed rectangle
                graphics.DrawPath(pen, path);

                // Reset transform to avoid affecting subsequent operations (optional)
                graphics.ResetTransform();

                // Save the result
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Transformed image saved: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report the error
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
            Console.Error.WriteLine(ex);
            throw;
        }
    }
}
