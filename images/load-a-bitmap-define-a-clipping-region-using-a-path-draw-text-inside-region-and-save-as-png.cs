using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it locally.
            // -----------------------------------------------------------------
            string sourcePath = Path.Combine(Environment.CurrentDirectory, "source.bmp");
            CreateSampleSourceImage(sourcePath);

            // -----------------------------------------------------------------
            // Step 2: Load the bitmap, apply a clipping region, draw text, and save as PNG.
            // -----------------------------------------------------------------
            string outputPath = Path.Combine(Environment.CurrentDirectory, "clipped_output.png");
            ProcessImageWithClipping(sourcePath, outputPath);

            Console.WriteLine($"Processing completed successfully. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    private static void CreateSampleSourceImage(string filePath)
    {
        // Create a 400x200 bitmap with a light background and a simple rectangle.
        using (var bmp = new Bitmap(400, 200))
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.LightYellow);

            // Draw a subtle border to make the source image recognizable.
            using (var pen = new Pen(Color.DarkGray, 2))
            {
                g.DrawRectangle(pen, 1, 1, bmp.Width - 2, bmp.Height - 2);
            }

            // Save as BMP (any format works; we will load it later).
            bmp.Save(filePath, ImageFormat.Bmp);
        }
    }

    private static void ProcessImageWithClipping(string inputPath, string outputPath)
    {
        // Load the bitmap from the file we just created.
        using (var bitmap = new Bitmap(inputPath))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Improve text rendering quality.
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // -----------------------------------------------------------------
            // Define a clipping region using a GraphicsPath (an ellipse here).
            // -----------------------------------------------------------------
            using (var clipPath = new GraphicsPath())
            {
                // Add an ellipse that occupies most of the image.
                clipPath.AddEllipse(50, 30, bitmap.Width - 100, bitmap.Height - 60);

                // Apply the clipping region to the graphics object.
                graphics.SetClip(clipPath);
                
                // -----------------------------------------------------------------
                // Draw text that will be clipped by the region.
                // -----------------------------------------------------------------
                string text = "Clipped Text Example";
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (var brush = new SolidBrush(Color.DarkRed))
                {
                    // Center the text within the image bounds.
                    var layoutRect = new RectangleF(0, 0, bitmap.Width, bitmap.Height);
                    var format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };

                    graphics.DrawString(text, font, brush, layoutRect, format);
                }
            }

            // -----------------------------------------------------------------
            // Save the modified bitmap as PNG.
            // -----------------------------------------------------------------
            bitmap.Save(outputPath, ImageFormat.Png);
        }
    }
}
