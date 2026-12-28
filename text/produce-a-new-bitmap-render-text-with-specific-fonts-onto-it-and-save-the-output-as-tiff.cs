using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define output file name in the current directory
        string outputFileName = "TextImage.tiff";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

        // Bitmap size
        const int width = 800;
        const int height = 200;

        try
        {
            // Create a new bitmap with a 32bpp pixel format (the only supported format in Aspose.Drawing)
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                    // Fill background
                    graphics.Clear(Color.LightGray);

                    // Define the text to draw
                    string text = "Aspose.Drawing – Sample TIFF Output";

                    // Choose a font that is likely to exist; fallback to a generic family if needed
                    FontFamily fontFamily;
                    try
                    {
                        fontFamily = new FontFamily("Arial");
                    }
                    catch (ArgumentException)
                    {
                        fontFamily = FontFamily.GenericSansSerif;
                    }

                    using (var font = new Font(fontFamily, 36f, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Measure the text to center it
                        SizeF textSize = graphics.MeasureString(text, font);
                        float x = (width - textSize.Width) / 2f;
                        float y = (height - textSize.Height) / 2f;

                        // Draw the text
                        graphics.DrawString(text, font, brush, x, y);
                    }

                    // Optional: draw a border around the image
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawRectangle(pen, 0, 0, width - 1, height - 1);
                    }
                }

                // Save the bitmap as a TIFF file
                bitmap.Save(outputPath, ImageFormat.Tiff);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                // Load the saved image just to confirm it can be read
                using (var savedImage = Image.FromFile(outputPath))
                {
                    Console.WriteLine($"TIFF image saved successfully to '{outputPath}'.");
                    Console.WriteLine($"Image dimensions: {savedImage.Width}x{savedImage.Height} pixels.");
                    Console.WriteLine($"Pixel format: {savedImage.PixelFormat}.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create the TIFF file at '{outputPath}'.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
