using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        // Use a temporary folder to avoid absolute paths and keep everything self‑contained.
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingArcDemo");
        Directory.CreateDirectory(tempFolder);

        string inputPath = Path.Combine(tempFolder, "input.bmp");
        string outputPath = Path.Combine(tempFolder, "output.png");

        try
        {
            // -----------------------------------------------------------------
            // 1. Create a simple source image (white background, 200x200 px).
            // -----------------------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the source image – this simulates "loading an existing image".
                bitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // 2. Load the image we just created.
            // -----------------------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                // -----------------------------------------------------------------
                // 3. Draw a green arc (90° sweep) onto the image.
                // -----------------------------------------------------------------
                using (var graphics = Graphics.FromImage(image))
                {
                    // High‑quality rendering (optional but nice for the demo).
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define the ellipse bounds for the arc.
                    var arcRect = new RectangleF(20, 20, width - 40, height - 40);

                    // Create a green pen with a visible thickness.
                    using (var pen = new Pen(Color.Green, 3))
                    {
                        // DrawArc(startAngle = 0°, sweepAngle = 90°) – clockwise.
                        graphics.DrawArc(pen, arcRect, 0f, 90f);
                    }
                }

                // -----------------------------------------------------------------
                // 4. Save the modified image as PNG.
                // -----------------------------------------------------------------
                image.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Arc drawn successfully. Output saved to: {outputPath}");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report it and exit with a non‑zero code.
            Console.Error.WriteLine("An error occurred while processing the image:");
            Console.Error.WriteLine(ex);
            return 1; // failure
        }
        finally
        {
            // Clean up the temporary input file; keep the output for verification.
            try
            {
                if (File.Exists(inputPath))
                    File.Delete(inputPath);
            }
            catch
            {
                // Ignored – best‑effort cleanup.
            }
        }
    }
}
