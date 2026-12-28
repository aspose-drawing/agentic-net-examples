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
        const int width = 350;
        const int height = 350;
        const string text = "Sample Graphics";
        const string outputFileName = "sample_graphics.png";

        try
        {
            // Ensure the output directory exists (current directory is fine)
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

            // Create a bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Set high‑quality rendering options
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Define font and brush
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        // Measure the text to center it
                        SizeF textSize = graphics.MeasureString(text, font);
                        float x = (width - textSize.Width) / 2f;
                        float y = (height - textSize.Height) / 2f;

                        // Draw the string
                        graphics.DrawString(text, font, brush, x, y);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Environment.Exit(1);
        }
    }
}
