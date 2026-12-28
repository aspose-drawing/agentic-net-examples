using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory (no absolute paths)
        string inputPath = Path.Combine(Environment.CurrentDirectory, "input.bmp");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "rotated_circles.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple input bitmap and save it locally.
            // ------------------------------------------------------------
            const int srcWidth = 200;
            const int srcHeight = 200;

            using (var inputBmp = new Bitmap(srcWidth, srcHeight))
            using (var gInput = Graphics.FromImage(inputBmp))
            {
                // Fill background with a light gray color
                gInput.Clear(Color.LightGray);

                // Draw a red rectangle to have something visible
                using (var pen = new Pen(Color.Red, 2))
                {
                    gInput.DrawRectangle(pen, 20, 20, srcWidth - 40, srcHeight - 40);
                }

                // Save as BMP (any format works for the demonstration)
                inputBmp.Save(inputPath, ImageFormat.Bmp);
            }

            // ------------------------------------------------------------
            // 2. Load the bitmap we just created.
            // ------------------------------------------------------------
            using (var source = (Bitmap)Image.FromFile(inputPath))
            {
                // ------------------------------------------------------------
                // 3. Prepare an output canvas large enough to hold the rotated image.
                // ------------------------------------------------------------
                // The diagonal of the source rectangle is the minimal square that can contain it after rotation.
                int canvasSize = (int)Math.Ceiling(Math.Sqrt(source.Width * source.Width + source.Height * source.Height));

                using (var outputBmp = new Bitmap(canvasSize, canvasSize))
                using (var g = Graphics.FromImage(outputBmp))
                {
                    // High‑quality rendering
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // ------------------------------------------------------------
                    // 4. Apply rotation around the centre of the canvas.
                    // ------------------------------------------------------------
                    // Move origin to centre, rotate, then move origin back to top‑left of source.
                    g.TranslateTransform(canvasSize / 2f, canvasSize / 2f);
                    g.RotateTransform(30f); // rotate 30 degrees clockwise
                    g.TranslateTransform(-source.Width / 2f, -source.Height / 2f);

                    // Draw the original image onto the rotated canvas
                    g.DrawImage(source, 0, 0, source.Width, source.Height);

                    // ------------------------------------------------------------
                    // 5. Draw multiple circles on top of the rotated image.
                    // ------------------------------------------------------------
                    // Reset transform so circles are positioned in canvas coordinates.
                    g.ResetTransform();

                    // Example: draw five circles of varying size and colour.
                    var circleColors = new[] { Color.Blue, Color.Green, Color.Orange, Color.Purple, Color.Yellow };
                    var random = new Random();

                    for (int i = 0; i < 5; i++)
                    {
                        int diameter = random.Next(30, 80);
                        int x = random.Next(0, canvasSize - diameter);
                        int y = random.Next(0, canvasSize - diameter);

                        using (var pen = new Pen(circleColors[i], 3))
                        {
                            g.DrawEllipse(pen, x, y, diameter, diameter);
                        }
                    }

                    // ------------------------------------------------------------
                    // 6. Save the final image as PNG.
                    // ------------------------------------------------------------
                    outputBmp.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Processing completed successfully. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine("An error occurred during processing:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
