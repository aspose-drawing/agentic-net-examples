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
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_text.png");

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(500, 200))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve visual quality
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                graphics.Clear(Color.White);

                // Create brushes and fonts
                using (var brush = new SolidBrush(Color.Black))
                using (var font1 = new Font("Arial", 28, FontStyle.Bold))
                using (var font2 = new Font("Times New Roman", 22, FontStyle.Italic))
                {
                    // Draw first line with the first font
                    graphics.DrawString(
                        "Hello, Aspose.Drawing!",
                        font1,
                        brush,
                        new PointF(10, 30));

                    // Draw second line with a different font
                    graphics.DrawString(
                        "Second line with a different font.",
                        font2,
                        brush,
                        new PointF(10, 90));
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
