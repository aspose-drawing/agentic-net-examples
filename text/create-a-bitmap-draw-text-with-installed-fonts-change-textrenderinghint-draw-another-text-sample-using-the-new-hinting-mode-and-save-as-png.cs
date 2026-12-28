using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 200;
        const string outputPath = "TextRenderingHintDemo.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear the background to white
                    graphics.Clear(Color.White);

                    // -------------------------------------------------
                    // 1. Draw text using the default TextRenderingHint
                    // -------------------------------------------------
                    using (var font = new Font("Arial", 36f, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        const string text1 = "Default Text Rendering";
                        graphics.DrawString(text1, font, brush, new PointF(20, 30));
                    }

                    // -------------------------------------------------
                    // 2. Change the rendering hint and draw another text
                    // -------------------------------------------------
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    using (var font = new Font("Arial", 36f, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkRed))
                    {
                        const string text2 = "AntiAliasGridFit Rendering";
                        graphics.DrawString(text2, font, brush, new PointF(20, 100));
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
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
