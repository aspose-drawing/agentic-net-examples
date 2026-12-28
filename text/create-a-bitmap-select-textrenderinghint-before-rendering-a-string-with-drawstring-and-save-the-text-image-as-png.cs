using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const string outputFileName = "text_image.png";

        try
        {
            // Create a bitmap that will hold the rendered text.
            using (var bitmap = new Bitmap(400, 200))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white so the text is visible.
                    graphics.Clear(Color.White);

                    // Select a high‑quality text rendering mode.
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Prepare font and brush resources.
                    using (var font = new Font("Arial", 36, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        string text = "Hello Aspose.Drawing!";
                        // Draw the string at a chosen location.
                        graphics.DrawString(text, font, brush, new PointF(10, 60));
                    }

                    // Save the bitmap as a PNG file.
                    bitmap.Save(outputFileName, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {Path.GetFullPath(outputFileName)}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
