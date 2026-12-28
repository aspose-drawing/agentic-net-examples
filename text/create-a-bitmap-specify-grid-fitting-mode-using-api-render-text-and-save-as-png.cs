using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory.
        string outputPath = "output.png";

        // Create a bitmap with a solid background.
        using (Bitmap bitmap = new Bitmap(400, 200))
        {
            // Obtain a Graphics object for drawing.
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Fill the background with a light gray color.
                using (SolidBrush backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                }

                // Set the grid‑fitting mode (text rendering hint) to improve text quality.
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                // Prepare the text to draw.
                string text = "Hello, Aspose.Drawing!";

                // Use a commonly available font; fallback to generic family if not installed.
                using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (SolidBrush textBrush = new SolidBrush(Color.DarkBlue))
                {
                    // Measure the text to center it.
                    SizeF textSize = graphics.MeasureString(text, font);
                    float x = (bitmap.Width - textSize.Width) / 2f;
                    float y = (bitmap.Height - textSize.Height) / 2f;

                    // Draw the string.
                    graphics.DrawString(text, font, textBrush, x, y);
                }
            }

            // Save the bitmap as PNG.
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image saved successfully to '{outputPath}'.");
    }
}
