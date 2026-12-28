using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare file paths in the current working directory
            string workingDir = Directory.GetCurrentDirectory();
            string tiffPath = Path.Combine(workingDir, "sample.tif");
            string pngPath = Path.Combine(workingDir, "output.png");

            // -------------------------------------------------
            // Step 1: Create a simple TIFF image as sample input
            // -------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with white
                    g.Clear(Color.White);

                    // Draw a light gray rectangle as a visual cue
                    using (var rectPen = new Pen(Color.LightGray, 1))
                    {
                        g.DrawRectangle(rectPen, 0, 0, sourceBitmap.Width - 1, sourceBitmap.Height - 1);
                    }
                }

                // Save as TIFF using Aspose.Drawing's ImageFormat
                sourceBitmap.Save(tiffPath, ImageFormat.Tiff);
                Console.WriteLine($"Created sample TIFF at: {tiffPath}");
            }

            // -------------------------------------------------
            // Step 2: Load the TIFF, draw a line and render text
            // -------------------------------------------------
            using (var loadedImage = Image.FromFile(tiffPath))
            {
                // Ensure we are working with a Bitmap (required for drawing)
                if (loadedImage is not Bitmap bitmap)
                {
                    throw new InvalidOperationException("Loaded image is not a bitmap and cannot be edited.");
                }

                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Draw a red diagonal line
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawLine(pen, 10, 10, bitmap.Width - 10, bitmap.Height - 10);
                    }

                    // Render text near the bottom
                    using (var font = new Font("Arial", 16, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        string text = "Hello Aspose";
                        var textSize = graphics.MeasureString(text, font);
                        var textPosition = new PointF(
                            (bitmap.Width - textSize.Width) / 2,
                            bitmap.Height - textSize.Height - 10);
                        graphics.DrawString(text, font, brush, textPosition);
                    }
                }

                // -------------------------------------------------
                // Step 3: Save the modified image as PNG
                // -------------------------------------------------
                bitmap.Save(pngPath, ImageFormat.Png);
                Console.WriteLine($"Converted PNG saved at: {pngPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
