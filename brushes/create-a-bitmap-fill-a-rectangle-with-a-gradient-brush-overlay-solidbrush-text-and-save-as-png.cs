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
            const int width = 400;
            const int height = 200;
            string outputPath = Path.Combine(Environment.CurrentDirectory, "gradient_text.png");

            // Create a bitmap with 32‑bpp ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Define the full‑image rectangle
                    var rect = new Rectangle(0, 0, width, height);

                    // Fill the rectangle with a vertical gradient brush
                    using (var gradientBrush = new LinearGradientBrush(
                               rect,
                               Color.DarkBlue,
                               Color.Cyan,
                               LinearGradientMode.Vertical))
                    {
                        graphics.FillRectangle(gradientBrush, rect);
                    }

                    // Prepare text drawing resources
                    string text = "Aspose.Drawing";
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        // Center the text
                        SizeF textSize = graphics.MeasureString(text, font);
                        PointF textPos = new PointF(
                            (width - textSize.Width) / 2f,
                            (height - textSize.Height) / 2f);

                        graphics.DrawString(text, font, textBrush, textPos);
                    }

                    // Ensure all drawing commands are flushed
                    graphics.Flush();

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
            }
            else
            {
                Console.WriteLine("Failed to save the image file.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
