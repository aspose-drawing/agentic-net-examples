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
            // Step 1: Create a sample source bitmap in memory
            byte[] sourcePng = CreateSampleBitmap(200, 200);

            // Step 2–5: Load, process, and save the image
            using (var inputStream = new MemoryStream(sourcePng))
            using (var sourceBitmap = new Bitmap(inputStream))
            using (var outputBitmap = new Bitmap(sourceBitmap.Width, sourceBitmap.Height))
            using (var graphics = Graphics.FromImage(outputBitmap))
            using (var clipPath = new GraphicsPath())
            using (var textBrush = new SolidBrush(Color.White))
            using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                // Define a circular clipping region covering the whole bitmap
                clipPath.AddEllipse(0, 0, sourceBitmap.Width, sourceBitmap.Height);
                graphics.SetClip(clipPath);

                // Draw the source image onto the output bitmap (clipped to the circle)
                graphics.DrawImage(sourceBitmap, 0, 0, sourceBitmap.Width, sourceBitmap.Height);

                // Draw anti‑aliased text inside the circle
                graphics.DrawString(
                    "Hello",
                    font,
                    textBrush,
                    new RectangleF(0, 0, sourceBitmap.Width, sourceBitmap.Height),
                    stringFormat);

                // Save the result as PNG (relative path) before disposing the bitmap
                const string outputFileName = "circular_text.png";
                outputBitmap.Save(outputFileName, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputFileName}'.");
            }
        }
        catch (Exception ex)
        {
            // Report the error and rethrow
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }

    /// <summary>
    /// Creates a simple bitmap with a gradient background and returns its PNG bytes.
    /// </summary>
    private static byte[] CreateSampleBitmap(int width, int height)
    {
        using (var bmp = new Bitmap(width, height))
        using (var g = Graphics.FromImage(bmp))
        using (var brush = new LinearGradientBrush(
            new Rectangle(0, 0, width, height),
            Color.LightSkyBlue,
            Color.SteelBlue,
            LinearGradientMode.ForwardDiagonal))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillRectangle(brush, 0, 0, width, height);

            // Draw a simple shape to make the source image non‑empty
            using (var pen = new Pen(Color.White, 4))
            {
                g.DrawEllipse(pen, width / 4, height / 4, width / 2, height / 2);
            }

            using (var ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }
    }
}
