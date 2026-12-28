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
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GraphicsDemo.png");

        try
        {
            // Create a 350x350 bitmap
            using (var bitmap = new Bitmap(350, 350))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Set high‑quality rendering options
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Define the text to draw
                    const string text = "Graphics Demo";

                    // Create a font (Arial, 24pt, bold)
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        // Measure the text to center it
                        SizeF textSize = graphics.MeasureString(text, font);
                        float x = (bitmap.Width - textSize.Width) / 2f;
                        float y = (bitmap.Height - textSize.Height) / 2f;

                        // Draw the text with a solid black brush
                        using (var brush = new SolidBrush(Color.Black))
                        {
                            graphics.DrawString(text, font, brush, x, y);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and is non‑empty
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
                }
                else
                {
                    Console.Error.WriteLine("Error: The saved PNG file is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: The PNG file was not created.");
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
