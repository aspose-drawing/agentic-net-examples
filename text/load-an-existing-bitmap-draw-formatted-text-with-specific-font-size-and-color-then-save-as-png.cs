using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a working directory in the temp folder.
            string workDir = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
            Directory.CreateDirectory(workDir);

            // Paths for the source bitmap and the final PNG.
            string sourcePath = Path.Combine(workDir, "source.bmp");
            string outputPath = Path.Combine(workDir, "output.png");

            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap (light‑gray background) and
            // save it locally.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(400, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightGray);
                }

                // Save as BMP – a format that Aspose.Drawing can read without extra codecs.
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap we just created.
            // -----------------------------------------------------------------
            using (var bitmap = new Bitmap(sourcePath))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // -----------------------------------------------------------------
                    // Step 3: Draw formatted text.
                    // -----------------------------------------------------------------
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        // Draw the string near the centre of the image.
                        var layoutRect = new RectangleF(0, 0, bitmap.Width, bitmap.Height);
                        var format = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };

                        graphics.DrawString("Hello, Aspose!", font, brush, layoutRect, format);
                    }

                    // -----------------------------------------------------------------
                    // Step 4: Save the modified image as PNG.
                    // -----------------------------------------------------------------
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Successfully saved PNG to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors clearly.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Environment.Exit(1);
        }
    }
}
