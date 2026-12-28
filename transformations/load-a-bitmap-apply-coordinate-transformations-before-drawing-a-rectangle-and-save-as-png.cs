using System;
using System.IO;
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

        // -----------------------------------------------------------------
        // Step 1: Create a simple source bitmap and save it locally.
        // -----------------------------------------------------------------
        // The bitmap will be 200x200 pixels with a light gray background.
        using (var sourceBitmap = new Bitmap(200, 200))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background
                g.Clear(Color.LightGray);

                // Draw a blue ellipse for visual reference
                using (var brush = new SolidBrush(Color.LightBlue))
                {
                    g.FillEllipse(brush, new Rectangle(20, 20, 160, 160));
                }
            }

            // Save the bitmap as BMP (any format works for the load step)
            sourceBitmap.Save(inputFile, ImageFormat.Bmp);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the bitmap, apply transformations, draw a rectangle.
        // -----------------------------------------------------------------
        // Load the previously saved bitmap.
        using (var bitmap = new Bitmap(inputFile))
        {
            // Obtain a Graphics object for drawing.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Apply a series of coordinate transformations:
                // 1. Translate the origin by (50, 50) pixels.
                // 2. Rotate the coordinate system by 30 degrees.
                // 3. Scale the drawing by 1.5 in both X and Y directions.
                graphics.TranslateTransform(50f, 50f);
                graphics.RotateTransform(30f);
                graphics.ScaleTransform(1.5f, 1.5f);

                // Create a red pen with a thickness of 3 pixels.
                using (var pen = new Pen(Color.Red, 3f))
                {
                    // Draw a rectangle at the transformed origin.
                    // The rectangle size is 100x50 before transformation.
                    var rect = new Rectangle(0, 0, 100, 50);
                    graphics.DrawRectangle(pen, rect);
                }
            }

            // -----------------------------------------------------------------
            // Step 3: Save the modified image as PNG.
            // -----------------------------------------------------------------
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Inform the user where the files are located.
        Console.WriteLine($"Input bitmap created at: {Path.GetFullPath(inputFile)}");
        Console.WriteLine($"Transformed image saved as PNG at: {Path.GetFullPath(outputFile)}");
    }
}
