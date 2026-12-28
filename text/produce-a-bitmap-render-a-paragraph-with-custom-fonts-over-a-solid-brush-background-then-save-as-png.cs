using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 200;
        const string outputPath = "sample_output.png";

        try
        {
            // Create a bitmap and obtain a graphics object for drawing
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill the entire bitmap with a solid background color
                using (var backgroundBrush = new SolidBrush(Color.LightBlue))
                {
                    graphics.FillRectangle(backgroundBrush, 0, 0, width, height);
                }

                // Text to render
                string text = "Hello, Aspose.Drawing! Custom Font Example.";

                // Use a font (system font for demonstration)
                using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                {
                    // Improve text rendering quality
                    graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

                    // Define where the text will be drawn
                    var layoutRect = new RectangleF(10, 10, width - 20, height - 20);

                    // Center the text both horizontally and vertically
                    using (var format = new StringFormat())
                    {
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Center;

                        // Brush for the text color
                        using (var textBrush = new SolidBrush(Color.DarkBlue))
                        {
                            graphics.DrawString(text, font, textBrush, layoutRect, format);
                        }
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to \"{outputPath}\"");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
