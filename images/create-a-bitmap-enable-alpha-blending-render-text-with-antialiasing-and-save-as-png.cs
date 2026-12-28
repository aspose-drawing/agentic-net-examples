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
        const string outputFile = "output.png";

        try
        {
            // Ensure the output directory exists (current directory is fine)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFile);

            // Create a bitmap with 32bpp ARGB (supports alpha)
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppPArgb))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background with transparent color
                    graphics.Clear(Color.Transparent);

                    // Enable high‑quality rendering and alpha blending
                    graphics.CompositingMode = CompositingMode.SourceOver;
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Draw a semi‑transparent rectangle to demonstrate alpha blending
                    using (var rectBrush = new SolidBrush(Color.FromArgb(128, 255, 0, 0))) // 50% red
                    {
                        var rect = new Rectangle(50, 50, 300, 100);
                        graphics.FillRectangle(rectBrush, rect);
                    }

                    // Prepare text drawing resources
                    const string text = "Hello, Aspose.Drawing!";
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    using (var textBrush = new SolidBrush(Color.FromArgb(200, 0, 0, 255))) // ~78% blue
                    {
                        // Measure text to center it vertically
                        var textSize = graphics.MeasureString(text, font);
                        float textX = 400; // arbitrary X position
                        float textY = (height - textSize.Height) / 2f;

                        graphics.DrawString(text, font, textBrush, new PointF(textX, textY));
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");

                // Verify that the file was created and is not empty
                if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
                {
                    Console.WriteLine("Verification passed: PNG file exists and contains data.");
                }
                else
                {
                    Console.Error.WriteLine("Verification failed: PNG file was not created correctly.");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
