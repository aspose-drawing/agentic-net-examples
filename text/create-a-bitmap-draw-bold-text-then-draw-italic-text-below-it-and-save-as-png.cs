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
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Use a high‑quality text rendering mode
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Prepare fonts and brush
                    using (var boldFont = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var italicFont = new Font("Arial", 24, FontStyle.Italic, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        // Draw bold text at the top
                        graphics.DrawString("Bold Text", boldFont, brush, new PointF(10, 20));

                        // Draw italic text below the bold text
                        graphics.DrawString("Italic Text", italicFont, brush, new PointF(10, 70));
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"Exception: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
