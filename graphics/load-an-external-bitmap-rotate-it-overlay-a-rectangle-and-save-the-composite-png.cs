using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // All operations are wrapped in a try block so that any failure is reported.
        try
        {
            // Prepare output directory (relative to the current working directory).
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // -----------------------------------------------------------------
            // 1. Create a sample source bitmap (200x200) and save it locally.
            // -----------------------------------------------------------------
            string sourcePath = Path.Combine(outputDir, "source.bmp");
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background.
                    g.Clear(Color.LightBlue);

                    // Draw a simple orange ellipse.
                    using (var brush = new SolidBrush(Color.Orange))
                    {
                        g.FillEllipse(brush, 50, 50, 100, 100);
                    }
                }

                // Save as BMP (any format works for the subsequent load).
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // 2. Load the bitmap we just created.
            // -----------------------------------------------------------------
            using (var original = new Bitmap(sourcePath))
            {
                // -----------------------------------------------------------------
                // 3. Rotate the image by 45 degrees.
                // -----------------------------------------------------------------
                // Create a new bitmap that will hold the rotated image.
                using (var rotated = new Bitmap(original.Width, original.Height))
                {
                    // Ensure the background is transparent for PNG output.
                    rotated.MakeTransparent();

                    using (Graphics g = Graphics.FromImage(rotated))
                    {
                        // High quality rendering.
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                        // Move origin to center, rotate, then move back.
                        g.TranslateTransform(original.Width / 2f, original.Height / 2f);
                        g.RotateTransform(45f);
                        g.TranslateTransform(-original.Width / 2f, -original.Height / 2f);

                        // Draw the original image onto the transformed graphics context.
                        g.DrawImage(original, 0, 0, original.Width, original.Height);
                    }

                    // -----------------------------------------------------------------
                    // 4. Overlay a red rectangle onto the rotated image.
                    // -----------------------------------------------------------------
                    using (Graphics g = Graphics.FromImage(rotated))
                    {
                        using (Pen pen = new Pen(Color.Red, 3))
                        {
                            // Inset rectangle by 20 pixels from each edge.
                            Rectangle rect = new Rectangle(20, 20, rotated.Width - 40, rotated.Height - 40);
                            g.DrawRectangle(pen, rect);
                        }
                    }

                    // -----------------------------------------------------------------
                    // 5. Save the final composite as PNG.
                    // -----------------------------------------------------------------
                    string resultPath = Path.Combine(outputDir, "result.png");
                    rotated.Save(resultPath, ImageFormat.Png);

                    Console.WriteLine($"Composite image saved successfully to: {resultPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any error and rethrow to ensure the process does not exit silently.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
