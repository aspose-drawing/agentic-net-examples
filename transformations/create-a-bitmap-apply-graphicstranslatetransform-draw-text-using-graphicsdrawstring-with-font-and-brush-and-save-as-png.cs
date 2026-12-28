using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "translated_text.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white so the text is visible
                    graphics.Clear(Color.White);

                    // Apply a translation transform (e.g., shift 50px right and 30px down)
                    graphics.TranslateTransform(50f, 30f);

                    // Prepare font and brush
                    using (var font = new Font("Arial", 24f, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Blue))
                    {
                        string text = "Hello, Aspose!";
                        // Draw the text at the origin; the transform moves it to the translated position
                        graphics.DrawString(text, font, brush, new PointF(0, 0));
                    }
                }

                // Save the resulting image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
