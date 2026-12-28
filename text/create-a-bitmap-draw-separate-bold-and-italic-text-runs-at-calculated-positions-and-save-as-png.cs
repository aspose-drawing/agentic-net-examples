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
            const int canvasWidth = 400;
            const int canvasHeight = 200;
            string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "text_demo.png");

            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Use a high‑quality text rendering mode
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Define the two fonts we need
                    using (var boldFont = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var italicFont = new Font("Arial", 24, FontStyle.Italic, GraphicsUnit.Point))
                    {
                        // Brush for drawing the text
                        using (var textBrush = new SolidBrush(Color.Black))
                        {
                            // First run: bold text
                            string boldText = "Bold Text";
                            SizeF boldSize = graphics.MeasureString(boldText, boldFont);
                            PointF boldPos = new PointF(20, (canvasHeight - boldSize.Height) / 2);
                            graphics.DrawString(boldText, boldFont, textBrush, boldPos);

                            // Second run: italic text, positioned after the bold text with a small gap
                            string italicText = "Italic Text";
                            float gap = 10f;
                            PointF italicPos = new PointF(boldPos.X + boldSize.Width + gap, boldPos.Y);
                            graphics.DrawString(italicText, italicFont, textBrush, italicPos);
                        }
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputFile}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex);
        }
    }
}
