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
        const int width = 300;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.gif");

        try
        {
            // Create a new bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    graphics.Clear(Color.White);

                    // Fill an ellipse with a semi‑transparent brush
                    using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.CornflowerBlue)))
                    {
                        graphics.FillEllipse(ellipseBrush, 20, 20, 260, 120);
                    }

                    // Draw the ellipse border
                    using (var pen = new Pen(Color.DarkBlue, 2))
                    {
                        graphics.DrawEllipse(pen, 20, 20, 260, 120);
                    }

                    // Render centered text using a font
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        string text = "Aspose.Drawing GIF";
                        SizeF textSize = graphics.MeasureString(text, font);
                        PointF textPos = new PointF((width - textSize.Width) / 2, 150);

                        using (var textBrush = new SolidBrush(Color.Black))
                        {
                            graphics.DrawString(text, font, textBrush, textPos);
                        }
                    }
                }

                // Save the bitmap as a GIF file
                bitmap.Save(outputPath, ImageFormat.Gif);
            }

            Console.WriteLine($"Image saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create GIF: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }
}
