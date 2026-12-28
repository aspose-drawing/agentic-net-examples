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
        try
        {
            const int width = 400;
            const int height = 200;

            // Determine a safe relative output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.png");

            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering options
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Fill the background with a solid color
                    using (var backgroundBrush = new SolidBrush(Color.CornflowerBlue))
                    {
                        graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                    }

                    // Prepare the text to draw
                    string text = "Hello, Aspose.Drawing!";

                    // Use a common installed font (Arial) – this avoids external font files
                    var fontFamily = new FontFamily("Arial");
                    using (var font = new Font(fontFamily, 32, FontStyle.Bold, GraphicsUnit.Point))
                    using (var textBrush = new SolidBrush(Color.White))
                    using (var format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    })
                    {
                        var layoutRect = new RectangleF(0, 0, width, height);
                        graphics.DrawString(text, font, textBrush, layoutRect, format);
                    }

                    // Optional: draw a thin border around the image
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawRectangle(pen, 0, 0, width - 1, height - 1);
                    }

                    // Save the bitmap as PNG using the standard ImageFormat
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
