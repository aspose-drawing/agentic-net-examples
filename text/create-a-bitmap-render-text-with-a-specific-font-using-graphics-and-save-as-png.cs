using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "sample_text.png");

        // Image dimensions
        const int width = 400;
        const int height = 200;

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    graphics.Clear(Color.White);

                    // Define the text to draw
                    const string text = "Hello, Aspose.Drawing!";

                    // Create a font (ensure the font exists on the host machine)
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Measure the text to center it
                        SizeF textSize = graphics.MeasureString(text, font);
                        float x = (width - textSize.Width) / 2f;
                        float y = (height - textSize.Height) / 2f;

                        // Brush for the text
                        using (var brush = new SolidBrush(Color.DarkBlue))
                        {
                            // Render the text onto the bitmap
                            graphics.DrawString(text, font, brush, x, y);
                        }
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report and rethrow
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
