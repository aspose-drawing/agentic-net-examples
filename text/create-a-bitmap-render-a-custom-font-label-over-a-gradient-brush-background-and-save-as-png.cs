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
            string outputPath = Path.Combine(Environment.CurrentDirectory, "gradient_label.png");

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Fill the background with a horizontal linear gradient
                    using (var gradientBrush = new LinearGradientBrush(
                               new Rectangle(0, 0, width, height),
                               Color.LightBlue,
                               Color.SlateBlue,
                               LinearGradientMode.Horizontal))
                    {
                        graphics.FillRectangle(gradientBrush, 0, 0, width, height);
                    }

                    // Prepare the text to draw
                    const string label = "Aspose.Drawing Demo";

                    // Use a common font; replace with a custom font file if desired
                    using (var font = new Font("Arial", 32, FontStyle.Bold, GraphicsUnit.Point))
                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        var format = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        };

                        graphics.DrawString(label, font, textBrush, new RectangleF(0, 0, width, height), format);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was written
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
            }
            else
            {
                Console.Error.WriteLine("Failed to save the image file.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
