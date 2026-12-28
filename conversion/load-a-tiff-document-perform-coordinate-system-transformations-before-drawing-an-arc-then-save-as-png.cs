using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current working directory.
        string tiffPath = Path.Combine(Environment.CurrentDirectory, "sample.tif");
        string pngPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        // Step 1: Create a simple TIFF image to work with.
        CreateSampleTiff(tiffPath);

        // Step 2: Load the TIFF, transform the coordinate system, draw an arc, and save as PNG.
        ProcessImage(tiffPath, pngPath);

        // Step 3: Verify that the PNG was created.
        if (File.Exists(pngPath))
        {
            FileInfo info = new FileInfo(pngPath);
            Console.WriteLine($"PNG saved successfully: {pngPath} ({info.Length} bytes)");
        }
        else
        {
            Console.Error.WriteLine("Failed to create the PNG output file.");
        }
    }

    private static void CreateSampleTiff(string path)
    {
        // Create a 200x200 white bitmap and draw a light gray border.
        using (Bitmap bmp = new Bitmap(200, 200, PixelFormat.Format24bppRgb))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                using (Pen borderPen = new Pen(Color.LightGray, 2))
                {
                    g.DrawRectangle(borderPen, 1, 1, bmp.Width - 2, bmp.Height - 2);
                }
            }

            // Save as TIFF using Aspose.Drawing's ImageFormat.Tiff.
            bmp.Save(path, ImageFormat.Tiff);
        }

        Console.WriteLine($"Sample TIFF created at: {path}");
    }

    private static void ProcessImage(string inputPath, string outputPath)
    {
        // Load the TIFF image.
        using (Image img = Image.FromFile(inputPath))
        {
            // Ensure we are working with a Bitmap for drawing.
            if (img is not Bitmap bitmap)
                throw new InvalidOperationException("Loaded image is not a bitmap.");

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // High quality rendering.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // -------------------------------------------------
                // Coordinate system transformation:
                // 1. Translate origin to the center of the image.
                // 2. Rotate 45 degrees clockwise.
                // 3. Scale X by 1.2 and Y by 0.8 (non‑uniform scaling).
                // -------------------------------------------------
                graphics.TranslateTransform(bitmap.Width / 2f, bitmap.Height / 2f);
                graphics.RotateTransform(45f);
                graphics.ScaleTransform(1.2f, 0.8f);

                // After the transforms, draw an arc centered at the new origin.
                // The arc will be defined in a rectangle that spans from -50 to +50 on both axes.
                RectangleF arcRect = new RectangleF(-50, -50, 100, 100);
                using (Pen arcPen = new Pen(Color.Red, 3))
                {
                    // Draw an arc from 0 to 270 degrees.
                    graphics.DrawArc(arcPen, arcRect, 0f, 270f);
                }

                // Reset transformations (optional, not needed before saving).
                graphics.ResetTransform();
            }

            // Save the modified image as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Processed image saved as PNG at: {outputPath}");
    }
}
