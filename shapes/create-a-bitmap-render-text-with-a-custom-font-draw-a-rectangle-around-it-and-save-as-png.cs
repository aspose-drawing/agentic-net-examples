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
        const int width = 400;
        const int height = 200;
        const string outputFile = "output.png";

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality text rendering
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Fill background
                    using (var backgroundBrush = new SolidBrush(Color.White))
                    {
                        graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                    }

                    // Define the text to render
                    const string text = "Hello, Aspose!";

                    // Use a non‑default font (custom in the sense of being explicitly chosen)
                    using (var font = new Font("Times New Roman", 36, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var textBrush = new SolidBrush(Color.Black))
                    {
                        // Measure the text size
                        SizeF textSize = graphics.MeasureString(text, font);

                        // Calculate position to centre the text
                        float textX = (width - textSize.Width) / 2f;
                        float textY = (height - textSize.Height) / 2f;

                        // Draw the text
                        graphics.DrawString(text, font, textBrush, textX, textY);

                        // Draw a rectangle around the text
                        using (var pen = new Pen(Color.Red, 2))
                        {
                            var rect = new RectangleF(textX, textY, textSize.Width, textSize.Height);
                            graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{Path.GetFullPath(outputFile)}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
