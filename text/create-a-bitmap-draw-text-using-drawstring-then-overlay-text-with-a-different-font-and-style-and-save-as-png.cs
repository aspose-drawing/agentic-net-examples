using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 200;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality text rendering
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Fill background with white
                    graphics.Clear(Color.White);

                    // First text: simple black Arial
                    using (var font1 = new Font("Arial", 24, FontStyle.Regular, GraphicsUnit.Point))
                    using (var brush1 = new SolidBrush(Color.Black))
                    {
                        graphics.DrawString("Hello World", font1, brush1, new PointF(20, 50));
                    }

                    // Second text: red, bold & italic, larger, slightly offset
                    using (var font2 = new Font("Arial", 36, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point))
                    using (var brush2 = new SolidBrush(Color.Red))
                    {
                        graphics.DrawString("Overlay", font2, brush2, new PointF(120, 100));
                    }

                    // Save the bitmap as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}' ({fileInfo.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"Error: The file '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: The file '{outputPath}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
