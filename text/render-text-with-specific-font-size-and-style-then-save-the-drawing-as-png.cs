using System;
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
        const string outputPath = "text_image.png";

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white
                    graphics.Clear(Color.White);

                    // Prepare the font (Arial, 24pt, Bold & Italic)
                    using (var fontFamily = new FontFamily("Arial"))
                    {
                        using (var font = new Font(fontFamily, 24, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point))
                        {
                            // Brush for the text color
                            using (var brush = new SolidBrush(Color.Black))
                            {
                                string text = "Hello, Aspose.Drawing!";

                                // Center the text within the bitmap
                                var textSize = graphics.MeasureString(text, font);
                                float x = (width - textSize.Width) / 2f;
                                float y = (height - textSize.Height) / 2f;

                                // Render the text
                                graphics.DrawString(text, font, brush, x, y);
                            }
                        }
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
