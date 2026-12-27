using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "sample.gif");

        try
        {
            // Create a new bitmap with the desired dimensions
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object to draw on the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Fill the background
                    graphics.Clear(Color.White);

                    // Create a solid brush for the shape
                    using (var brush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                    {
                        // Fill an ellipse that fits inside the bitmap with a margin
                        graphics.FillEllipse(brush, 20, 20, width - 40, height - 40);
                    }

                    // Draw a thin black outline around the ellipse
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawEllipse(pen, 20, 20, width - 40, height - 40);
                    }
                }

                // Save the bitmap as a GIF image
                bitmap.Save(outputPath, ImageFormat.Gif);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"GIF image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Failed to create a valid GIF file.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
