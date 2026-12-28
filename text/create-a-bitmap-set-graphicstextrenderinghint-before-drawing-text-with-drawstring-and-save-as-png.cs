using System;
using System.IO;
using System.Drawing;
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
            // Create a new bitmap with the desired dimensions.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing on the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white.
                    graphics.Clear(Color.White);

                    // Set a high‑quality text rendering hint.
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Prepare the font and brush.
                    using (var font = new Font("Arial", 32, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        const string text = "Hello, Aspose.Drawing!";
                        // Draw the text at a chosen location.
                        graphics.DrawString(text, font, brush, new PointF(10, 70));
                    }
                }

                // Save the bitmap as a PNG file.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty.
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Image saved successfully to '{outputPath}' ({info.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"The file '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the image file '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
