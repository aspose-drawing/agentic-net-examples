using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // All operations are wrapped in a try/catch so that failures are reported.
        try
        {
            // -----------------------------------------------------------------
            // 1. Create a sample source image (200x200) with a simple drawing.
            // -----------------------------------------------------------------
            string tempDir = Path.GetTempPath();
            string sourcePath = Path.Combine(tempDir, "source_image.png");
            const int srcWidth = 200;
            const int srcHeight = 200;

            using (var sourceBitmap = new Bitmap(srcWidth, srcHeight, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background
                g.Clear(Color.LightGray);

                // Draw a red ellipse
                using (var brush = new SolidBrush(Color.Red))
                {
                    g.FillEllipse(brush, 20, 20, srcWidth - 40, srcHeight - 40);
                }

                // Save the source image
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
                Console.WriteLine($"Source image created at: {sourcePath}");
            }

            // -----------------------------------------------------------------
            // 2. Load the source image.
            // -----------------------------------------------------------------
            using (var sourceImage = Image.FromFile(sourcePath))
            {
                // -----------------------------------------------------------------
                // 3. Prepare a destination bitmap that can contain the sheared image.
                //    Vertical shear will shift points horizontally based on Y,
                //    so we increase the width accordingly.
                // -----------------------------------------------------------------
                const float shearFactor = 0.3f; // vertical shear amount
                int extraWidth = (int)Math.Ceiling(sourceImage.Height * Math.Abs(shearFactor));
                int destWidth = sourceImage.Width + extraWidth;
                int destHeight = sourceImage.Height;

                using (var destBitmap = new Bitmap(destWidth, destHeight, PixelFormat.Format32bppArgb))
                using (var graphics = Graphics.FromImage(destBitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // -----------------------------------------------------------------
                    // 4. Apply vertical shear transformation.
                    // -----------------------------------------------------------------
                    var shearMatrix = new Matrix();
                    // Shear( shearX, shearY ) – shearY creates vertical shear.
                    shearMatrix.Shear(0f, shearFactor);
                    graphics.Transform = shearMatrix;

                    // Draw the source image onto the transformed graphics context.
                    // The image is drawn at (0,0) before the shear is applied.
                    graphics.DrawImage(sourceImage, new Point(0, 0));

                    // Reset transform to identity before drawing the rectangle.
                    graphics.ResetTransform();

                    // -----------------------------------------------------------------
                    // 5. Draw a blue rectangle around the original image bounds.
                    // -----------------------------------------------------------------
                    using (var pen = Pens.Blue)
                    {
                        // The rectangle should match the original image size and position.
                        var rect = new Rectangle(0, 0, sourceImage.Width, sourceImage.Height);
                        graphics.DrawRectangle(pen, rect);
                    }

                    // -----------------------------------------------------------------
                    // 6. Save the resulting image as PNG.
                    // -----------------------------------------------------------------
                    string outputPath = Path.Combine(tempDir, "sheared_with_rectangle.png");
                    destBitmap.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Output image saved at: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero status code.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
