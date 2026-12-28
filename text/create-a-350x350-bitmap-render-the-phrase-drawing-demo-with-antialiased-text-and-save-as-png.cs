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
        // Define output file path relative to the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "drawing_demo.png");

        // Create a 350x350 bitmap
        using (var bitmap = new Bitmap(350, 350))
        {
            // Obtain a graphics object from the bitmap
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.White);

                // Enable high‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Prepare font and brush
                using (var font = new Font("Arial", 32, FontStyle.Bold, GraphicsUnit.Point))
                using (var brush = new SolidBrush(Color.Black))
                using (var format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;

                    // Define drawing rectangle (entire bitmap)
                    var rect = new RectangleF(0, 0, bitmap.Width, bitmap.Height);

                    // Draw the text
                    graphics.DrawString("Drawing Demo", font, brush, rect, format);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to: {outputFile}");
    }
}
