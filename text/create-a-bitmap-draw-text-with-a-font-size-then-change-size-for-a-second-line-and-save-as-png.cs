using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        try
        {
            // Define image size
            const int width = 400;
            const int height = 200;

            // Create a new bitmap and obtain a graphics object
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.White);

                // Use a high‑quality text rendering mode
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Create a black brush for drawing text
                using (var brush = new SolidBrush(Color.Black))
                {
                    // First line – larger font
                    using (var largeFont = new Font("Arial", 24))
                    {
                        graphics.DrawString(
                            "First line – large font",
                            largeFont,
                            brush,
                            new PointF(10, 10));
                    }

                    // Second line – smaller font
                    using (var smallFont = new Font("Arial", 12))
                    {
                        graphics.DrawString(
                            "Second line – small font",
                            smallFont,
                            brush,
                            new PointF(10, 60));
                    }
                }

                // Determine output path (relative to the current directory)
                string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }

            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any error – do not swallow
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
