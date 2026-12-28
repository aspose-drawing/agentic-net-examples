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
        const int width = 400;
        const int height = 200;
        const string outputPath = "output.png";

        try
        {
            // Create a fresh bitmap with a transparent background.
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    graphics.Clear(Color.White);

                    // Draw a blue line using a disposable Pen.
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawLine(pen, new Point(20, 20), new Point(width - 20, height - 20));
                    }

                    // Render text with a blue brush.
                    using (var brush = new SolidBrush(Color.Blue))
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Hello Aspose!";
                        var textSize = graphics.MeasureString(text, font);
                        // Center the text.
                        var textPosition = new PointF(
                            (width - textSize.Width) / 2,
                            (height - textSize.Height) / 2);
                        graphics.DrawString(text, font, brush, textPosition);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has content.
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}' ({fileInfo.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"Error: The file '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: The file '{outputPath}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors.
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
