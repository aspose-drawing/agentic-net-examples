using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        const int width = 600;
        const int height = 300;
        const string text = "Hello World";
        const string outputFileName = "HelloWorld.png";

        try
        {
            // Create a new bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Set high‑quality text rendering
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define font and brush
                    using (var font = new Font("Arial", 48))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        // Measure the text to center it (optional)
                        var textSize = graphics.MeasureString(text, font);
                        float x = (width - textSize.Width) / 2f;
                        float y = (height - textSize.Height) / 2f;

                        // Draw the string
                        graphics.DrawString(text, font, brush, x, y);
                    }
                }

                // Determine a safe output path (relative to the current directory)
                string outputPath = Path.Combine(Environment.CurrentDirectory, outputFileName);

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }

            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
