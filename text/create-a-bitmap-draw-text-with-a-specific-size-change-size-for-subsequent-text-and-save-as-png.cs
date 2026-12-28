using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        // Ensure any previous file is removed to avoid confusion
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Create a bitmap, draw two lines of text with different font sizes, and save as PNG
        try
        {
            // 1. Create a bitmap with a white background
            using (var bitmap = new Bitmap(400, 200))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Use high‑quality text rendering
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // First text: larger font
                    using (var largeFont = new Font(FontFamily.GenericSansSerif, 24f, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        graphics.DrawString(
                            "Large Text",
                            largeFont,
                            brush,
                            new PointF(20f, 30f));
                    }

                    // Second text: smaller font
                    using (var smallFont = new Font(FontFamily.GenericSansSerif, 12f, FontStyle.Regular, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkRed))
                    {
                        graphics.DrawString(
                            "Smaller Text",
                            smallFont,
                            brush,
                            new PointF(20f, 80f));
                    }
                }

                // 2. Save the bitmap as PNG using Aspose.Drawing's ImageFormat
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                throw new InvalidOperationException("The image file was not created or is empty.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report and rethrow
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
