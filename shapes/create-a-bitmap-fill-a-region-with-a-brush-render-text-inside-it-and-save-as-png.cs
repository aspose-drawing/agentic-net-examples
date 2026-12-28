using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 200;
        const string outputFileName = "output.png";

        try
        {
            // Determine output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

            // Create bitmap and draw on it
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Fill background with a vertical gradient
                using (var gradientBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.LightBlue,
                    Color.SteelBlue,
                    LinearGradientMode.Vertical))
                {
                    graphics.FillRectangle(gradientBrush, 0, 0, width, height);
                }

                const string text = "Aspose.Drawing Demo";

                // Draw centered text
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                {
                    SizeF textSize = graphics.MeasureString(text, font);
                    float textX = (width - textSize.Width) / 2f;
                    float textY = (height - textSize.Height) / 2f;

                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        graphics.DrawString(text, font, textBrush, textX, textY);
                    }
                }

                // Save bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image saved successfully to: {outputPath}");

            // Verify file existence and report size
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"File size: {info.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to locate the saved image file.");
                return 1;
            }

            return 0; // success
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1; // indicate failure
        }
    }
}
