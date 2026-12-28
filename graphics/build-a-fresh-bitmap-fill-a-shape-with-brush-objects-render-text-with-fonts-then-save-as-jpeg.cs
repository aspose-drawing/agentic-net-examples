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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample_output.jpg");

        // Create a fresh bitmap (800x600 pixels)
        using (Bitmap bitmap = new Bitmap(800, 600))
        {
            // Obtain a Graphics object for drawing
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

                // 1. Fill the background with a vertical linear gradient
                using (LinearGradientBrush backgroundBrush = new LinearGradientBrush(
                           new Point(0, 0),
                           new Point(0, bitmap.Height),
                           Color.LightSkyBlue,
                           Color.SteelBlue))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                }

                // 2. Draw a filled ellipse in the center
                Rectangle ellipseRect = new Rectangle(150, 100, 500, 300);
                using (SolidBrush ellipseBrush = new SolidBrush(Color.FromArgb(180, Color.Orange)))
                {
                    graphics.FillEllipse(ellipseBrush, ellipseRect);
                }

                // 3. Outline the ellipse with a thick pen
                using (Pen ellipsePen = new Pen(Color.DarkOrange, 5))
                {
                    graphics.DrawEllipse(ellipsePen, ellipseRect);
                }

                // 4. Draw a rectangle border around the whole image
                using (Pen borderPen = new Pen(Color.White, 3))
                {
                    graphics.DrawRectangle(borderPen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                }

                // 5. Render centered text over the ellipse
                string text = "Aspose.Drawing Demo";
                using (Font font = new Font("Arial", 48, FontStyle.Bold, GraphicsUnit.Point))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    StringFormat format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };

                    graphics.DrawString(text, font, textBrush, new RectangleF(0, 0, bitmap.Width, bitmap.Height), format);
                }
            }

            // Save the bitmap as JPEG
            bitmap.Save(outputPath, ImageFormat.Jpeg);
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
