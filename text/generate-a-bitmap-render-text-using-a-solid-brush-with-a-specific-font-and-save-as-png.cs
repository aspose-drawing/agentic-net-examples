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
        const int width = 400;
        const int height = 200;
        const string text = "Hello Aspose.Drawing!";
        const string fontName = "Arial";
        const float fontSize = 24f;
        const string outputFileName = "output.png";

        try
        {
            // Create a bitmap as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Improve rendering quality.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Fill background.
                using (var backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                }

                // Draw text.
                using (var font = new Font(fontName, fontSize, FontStyle.Bold, GraphicsUnit.Point))
                using (var textBrush = new SolidBrush(Color.Blue))
                {
                    var location = new PointF(10f, 10f);
                    graphics.DrawString(text, font, textBrush, location);
                }

                // Save as PNG.
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);
                bitmap.Save(outputPath, ImageFormat.Png);

                // Verify file creation.
                if (File.Exists(outputPath))
                {
                    long fileSize = new FileInfo(outputPath).Length;
                    if (fileSize > 0)
                    {
                        Console.WriteLine($"Image successfully saved to '{outputPath}' ({fileSize} bytes).");
                    }
                    else
                    {
                        Console.Error.WriteLine($"Error: File '{outputPath}' was created but is empty.");
                    }
                }
                else
                {
                    Console.Error.WriteLine($"Error: Failed to create the output file '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            // Report unexpected errors.
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
