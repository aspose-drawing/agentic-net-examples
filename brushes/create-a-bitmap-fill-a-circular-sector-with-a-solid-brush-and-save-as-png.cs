using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static int Main(string[] args)
    {
        const int width = 200;
        const int height = 200;
        const string outputPath = "sector.png";

        try
        {
            // Create a bitmap with 32‑bit ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Define the bounding rectangle for the full ellipse (int version required by Aspose.Drawing)
                    var rect = new Rectangle(0, 0, width, height);

                    // Fill a circular sector (pie slice) – start at 0°, sweep 90°
                    using (var brush = new SolidBrush(Color.Red))
                    {
                        graphics.FillPie(brush, rect, 0f, 90f);
                    }

                    // Draw the outline of the full circle for reference
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawEllipse(pen, rect);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and has a reasonable size
            if (File.Exists(outputPath))
            {
                var fileInfo = new FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}' ({fileInfo.Length} bytes).");
                    return 0; // success
                }

                Console.Error.WriteLine($"File '{outputPath}' was created but is empty.");
                return 1;
            }

            Console.Error.WriteLine($"Failed to create the output file '{outputPath}'.");
            return 1;
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
