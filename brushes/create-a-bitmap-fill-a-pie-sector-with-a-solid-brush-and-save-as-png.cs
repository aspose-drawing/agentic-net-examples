using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "pie.png");

        try
        {
            // Create a 200x200 pixel bitmap with 32‑bit ARGB format
            using (Bitmap bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve visual quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Define a solid red brush
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 255, 0, 0)))
                    {
                        // Define the bounding rectangle for the pie
                        Rectangle bounds = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

                        // Fill a pie sector: start angle 0°, sweep angle 120°
                        graphics.FillPie(brush, bounds, 0f, 120f);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and report its size
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                Console.WriteLine($"Image saved successfully: {outputPath}");
                Console.WriteLine($"File size: {info.Length} bytes");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
