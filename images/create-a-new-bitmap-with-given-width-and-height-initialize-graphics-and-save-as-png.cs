using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define dimensions for the new bitmap
        const int width = 400;
        const int height = 300;

        // Determine output file path (relative to the current directory)
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        // Create the bitmap, draw onto it, and save as PNG.
        // All disposable objects are wrapped in using statements to ensure proper cleanup.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object for drawing
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve rendering quality
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                // Fill background with a light gray color
                using (var backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                }

                // Draw a blue ellipse centered in the bitmap
                using (var ellipsePen = new Pen(Color.Blue, 4))
                {
                    int ellipseMargin = 20;
                    graphics.DrawEllipse(
                        ellipsePen,
                        ellipseMargin,
                        ellipseMargin,
                        width - 2 * ellipseMargin,
                        height - 2 * ellipseMargin);
                }

                // Draw a red diagonal line
                using (var linePen = new Pen(Color.Red, 2))
                {
                    graphics.DrawLine(linePen, 0, 0, width, height);
                }

                // Add some text in the center
                using (var textBrush = new SolidBrush(Color.Black))
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                {
                    string text = "Aspose.Drawing Demo";
                    SizeF textSize = graphics.MeasureString(text, font);
                    PointF textPos = new PointF(
                        (width - textSize.Width) / 2,
                        (height - textSize.Height) / 2);
                    graphics.DrawString(text, font, textBrush, textPos);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        Console.WriteLine($"Bitmap created and saved successfully to: {outputFile}");
    }
}
