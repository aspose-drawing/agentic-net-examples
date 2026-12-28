using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 500;
        const int height = 300;
        const string outputPath = "output.png";

        try
        {
            // Create a bitmap that will hold the final image
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    graphics.Clear(Color.White);

                    // First piece of text – large bold Arial
                    using (var font1 = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush1 = new SolidBrush(Color.DarkBlue))
                    {
                        graphics.DrawString("Hello, Aspose!", font1, brush1, new PointF(20, 30));
                    }

                    // Second piece – italic Times New Roman
                    using (var font2 = new Font("Times New Roman", 24, FontStyle.Italic, GraphicsUnit.Point))
                    using (var brush2 = new SolidBrush(Color.DarkGreen))
                    {
                        graphics.DrawString("Drawing with", font2, brush2, new PointF(20, 100));
                    }

                    // Third piece – regular Segoe UI, smaller
                    using (var font3 = new Font("Segoe UI", 18, FontStyle.Regular, GraphicsUnit.Point))
                    using (var brush3 = new SolidBrush(Color.Maroon))
                    {
                        graphics.DrawString("multiple fonts", font3, brush3, new PointF(20, 140));
                    }

                    // Fourth piece – underline and strikeout
                    using (var font4 = new Font("Courier New", 20, FontStyle.Underline | FontStyle.Strikeout, GraphicsUnit.Point))
                    using (var brush4 = new SolidBrush(Color.Purple))
                    {
                        graphics.DrawString("Styled Text", font4, brush4, new PointF(20, 180));
                    }

                    // Optional: draw a decorative rectangle around the text block
                    using (var pen = new Pen(Color.Gray, 2))
                    {
                        var rect = new RectangleF(10, 10, width - 20, height - 20);
                        graphics.DrawRectangle(pen, Rectangle.Round(rect));
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
