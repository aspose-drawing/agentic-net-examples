using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 350;
        const int height = 350;
        const string text = "Graphics API";
        const string outputFile = "GraphicsAPI.png";

        // Create a bitmap that will hold the drawing
        using (Bitmap bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // High‑quality rendering settings
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                graphics.Clear(Color.White);

                // Define the font and brush
                using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (Brush brush = new SolidBrush(Color.Black))
                {
                    // Use a typographic StringFormat for precise layout
                    using (StringFormat format = new StringFormat(StringFormat.GenericTypographic))
                    {
                        // Measure the text to centre it
                        SizeF textSize = graphics.MeasureString(text, font, new SizeF(width, height), format);
                        float x = (width - textSize.Width) / 2f;
                        float y = (height - textSize.Height) / 2f;

                        // Draw the string
                        graphics.DrawString(text, font, brush, x, y, format);
                    }
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        Console.WriteLine($"Image saved to '{outputFile}'.");
    }
}
