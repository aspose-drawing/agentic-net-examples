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
        // Output file path (relative to the current directory)
        string outputFile = Path.Combine(Environment.CurrentDirectory, "TextRenderingHintDemo.png");

        // Create a bitmap to draw on
        using (Bitmap bitmap = new Bitmap(400, 200))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear background
                graphics.Clear(Color.White);

                // Font and brush to be reused
                using (Font font = new Font(FontFamily.GenericSansSerif, 24, FontStyle.Regular))
                using (SolidBrush brush = new SolidBrush(Color.Black))
                {
                    // First sample: default text rendering hint
                    graphics.TextRenderingHint = TextRenderingHint.SystemDefault;
                    graphics.DrawString("SystemDefault Rendering", font, brush, new PointF(10, 20));

                    // Second sample: change rendering hint to AntiAlias
                    graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
                    graphics.DrawString("AntiAlias Rendering", font, brush, new PointF(10, 80));
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }
        }

        Console.WriteLine($"Image saved successfully to: {outputFile}");
    }
}
