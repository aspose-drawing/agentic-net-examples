using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "caption.png");

        // Create a bitmap that will hold the final image
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // ---------- Gradient background ----------
                using (var gradientBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.FromArgb(30, 30, 80),   // dark left
                    Color.FromArgb(80, 30, 120), // bright right
                    LinearGradientMode.Horizontal))
                {
                    graphics.FillRectangle(gradientBrush, 0, 0, width, height);
                }

                // ---------- Custom font ----------
                // Use a system-installed font (e.g., Arial) as a simple custom font.
                using (var customFont = new Font("Arial", 48f, FontStyle.Bold, GraphicsUnit.Point))
                {
                    // ---------- Caption ----------
                    const string caption = "Aspose.Drawing Sample";

                    // Measure the rendered size so we can centre the text
                    SizeF textSize = graphics.MeasureString(caption, customFont);
                    float textX = (width - textSize.Width) / 2f;
                    float textY = (height - textSize.Height) / 2f;

                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        graphics.DrawString(caption, customFont, textBrush, textX, textY);
                    }
                }
            }

            // Save the bitmap as a PNG file
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        // Verify that the file was created successfully
        if (File.Exists(outputPath))
        {
            var info = new FileInfo(outputPath);
            Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
        }
        else
        {
            // Report the error clearly
            Console.Error.WriteLine("ERROR: The image file was not created.");
        }
    }
}
