using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPath = "sample_input.png";
        const string outputPath = "sample_output.png";

        try
        {
            // Create a sample PNG image if it does not already exist.
            if (!File.Exists(inputPath))
            {
                CreateSampleImage(inputPath);
                Console.WriteLine($"Created sample input image: {inputPath}");
            }

            // Load the PNG image.
            using (var bitmap = new Bitmap(inputPath))
            {
                // Draw a thick border around the image.
                using (var graphics = Graphics.FromImage(bitmap))
                using (var pen = new Pen(Color.Blue, 10))
                {
                    // The pen draws centered on the line; offset to keep the border fully inside.
                    int offset = (int)Math.Ceiling(pen.Width / 2);
                    var rect = new Rectangle(
                        offset,
                        offset,
                        bitmap.Width - 1 - 2 * offset,
                        bitmap.Height - 1 - 2 * offset);

                    graphics.DrawRectangle(pen, rect);
                }

                // Save the modified image as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Saved image with border to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions; report them.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }

    private static void CreateSampleImage(string path)
    {
        const int width = 200;
        const int height = 150;

        using (var bmp = new Bitmap(width, height))
        using (var graphics = Graphics.FromImage(bmp))
        using (var backgroundBrush = new SolidBrush(Color.LightGray))
        {
            // Fill background.
            graphics.FillRectangle(backgroundBrush, 0, 0, width, height);

            // Draw some sample text.
            using (var textBrush = new SolidBrush(Color.Black))
            using (var font = new Font("Arial", 20, FontStyle.Bold))
            {
                const string text = "Sample";
                var textSize = graphics.MeasureString(text, font);
                float x = (width - textSize.Width) / 2;
                float y = (height - textSize.Height) / 2;
                graphics.DrawString(text, font, textBrush, x, y);
            }

            // Save as PNG.
            bmp.Save(path, ImageFormat.Png);
        }
    }
}
