using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output path relative to the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // Create an 800x800 bitmap
            using (var bitmap = new Bitmap(800, 800))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Set high‑quality text rendering
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Prepare drawing resources
                    using (var font = new Font("Arial", 48, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        string text = "Hello, Aspose!";
                        var location = new PointF(50, 350); // Roughly centered vertically

                        // Render the text
                        graphics.DrawString(text, font, brush, location);
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
                }
                else
                {
                    Console.WriteLine($"Image file was created but is empty: {outputPath}");
                }
            }
            else
            {
                Console.WriteLine($"Failed to create the image file at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report the error and rethrow to avoid silent failure
            Console.Error.WriteLine($"Error during image creation: {ex.Message}");
            throw;
        }
    }
}
