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
        // Define the output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample.png");

        try
        {
            // Create a 350x350 bitmap
            using (var bitmap = new Bitmap(350, 350))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: fill the background with white
                    graphics.Clear(Color.White);

                    // Enable anti‑aliased rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Prepare drawing resources
                    using (var font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        const string text = "Sample Text";

                        // Measure the text to centre it
                        SizeF textSize = graphics.MeasureString(text, font);
                        float x = (bitmap.Width - textSize.Width) / 2f;
                        float y = (bitmap.Height - textSize.Height) / 2f;

                        // Draw the text
                        graphics.DrawString(text, font, brush, x, y);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created successfully
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Image saved successfully to '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
