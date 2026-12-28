using System;
using System.IO;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define output file name in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "text_gridfit.png");

        try
        {
            // Create a bitmap to draw on
            using (Bitmap bitmap = new Bitmap(600, 200))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering for shapes (optional)
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Fill background
                    graphics.Clear(Color.White);

                    // Common font and brush
                    using (Font font = new Font(FontFamily.GenericSansSerif, 36, FontStyle.Regular, GraphicsUnit.Pixel))
                    using (SolidBrush blackBrush = new SolidBrush(Color.Black))
                    using (SolidBrush blueBrush = new SolidBrush(Color.Blue))
                    {
                        // -------------------------------------------------
                        // 1. Draw text with default hinting (SystemDefault)
                        // -------------------------------------------------
                        graphics.TextRenderingHint = TextRenderingHint.SystemDefault;
                        string sampleText = "Default Hinting";
                        PointF point1 = new PointF(20, 30);
                        graphics.DrawString(sampleText, font, blackBrush, point1);

                        // -------------------------------------------------
                        // 2. Enable grid fitting and draw second sample
                        // -------------------------------------------------
                        graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
                        string gridFitText = "Grid‑Fit Hinting";
                        PointF point2 = new PointF(20, 100);
                        graphics.DrawString(gridFitText, font, blueBrush, point2);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any error – do not swallow
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
