using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths relative to the current directory
            string currentDir = Directory.GetCurrentDirectory();
            string jpegPath = Path.Combine(currentDir, "sample_input.jpg");
            string pngPath = Path.Combine(currentDir, "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple JPEG image to act as our input source.
            // -----------------------------------------------------------------
            CreateSampleJpeg(jpegPath);

            // -----------------------------------------------------------------
            // Step 2: Load the JPEG, apply transformations, draw an arc,
            //         fill a shape, and save the result as PNG.
            // -----------------------------------------------------------------
            ProcessImage(jpegPath, pngPath);

            Console.WriteLine($"Processing completed successfully. PNG saved to: {pngPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    private static void CreateSampleJpeg(string path)
    {
        // Create a 200x200 bitmap, draw a rectangle, and save as JPEG.
        using (var bitmap = new Bitmap(200, 200))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.LightGray);

                using (var pen = new Pen(Color.Blue, 3))
                {
                    graphics.DrawRectangle(pen, 20, 20, 160, 160);
                }

                using (var brush = new SolidBrush(Color.FromArgb(80, Color.Green)))
                {
                    graphics.FillEllipse(brush, 50, 50, 100, 100);
                }
            }

            // Ensure the directory exists (it will, but defensive programming)
            string dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            bitmap.Save(path, ImageFormat.Jpeg);
        }
    }

    private static void ProcessImage(string inputPath, string outputPath)
    {
        // Load the source JPEG image.
        using (var sourceImage = Image.FromFile(inputPath))
        {
            // Create a destination bitmap with the same dimensions.
            using (var destBitmap = new Bitmap(sourceImage.Width, sourceImage.Height))
            {
                using (var graphics = Graphics.FromImage(destBitmap))
                {
                    // High quality rendering settings.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Draw the original image onto the destination.
                    graphics.DrawImage(sourceImage, 0, 0, sourceImage.Width, sourceImage.Height);

                    // ---------------------------------------------------------
                    // Apply coordinate system transformations:
                    //   1. Translate to the centre of the image.
                    //   2. Rotate 45 degrees.
                    //   3. Scale down to 80% on both axes.
                    // ---------------------------------------------------------
                    graphics.TranslateTransform(sourceImage.Width / 2f, sourceImage.Height / 2f);
                    graphics.RotateTransform(45);
                    graphics.ScaleTransform(0.8f, 0.8f);

                    // ---------------------------------------------------------
                    // Draw a red arc (half circle) centered at the transformed origin.
                    // ---------------------------------------------------------
                    using (var arcPen = new Pen(Color.Red, 2))
                    {
                        // Rectangle defining the arc bounds (centered at 0,0 after transform)
                        RectangleF arcRect = new RectangleF(-50, -50, 100, 100);
                        graphics.DrawArc(arcPen, arcRect, 0, 180);
                    }

                    // ---------------------------------------------------------
                    // Fill an ellipse with a semi‑transparent yellow brush.
                    // ---------------------------------------------------------
                    using (var fillBrush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    {
                        RectangleF ellipseRect = new RectangleF(-40, -40, 80, 80);
                        graphics.FillEllipse(fillBrush, ellipseRect);
                    }

                    // Reset transformations to default (optional, not required before saving)
                    graphics.ResetTransform();
                }

                // Save the resulting bitmap as PNG.
                destBitmap.Save(outputPath, ImageFormat.Png);
            }
        }
    }
}
