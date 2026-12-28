using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current working directory)
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "ellipses.png");

        // Create a bitmap to draw on
        using (Bitmap bitmap = new Bitmap(400, 300))
        {
            // Obtain a Graphics object from the bitmap
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Enable high‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);

                // First ellipse – semi‑transparent red
                using (SolidBrush redBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                {
                    graphics.FillEllipse(redBrush, new RectangleF(50, 50, 200, 150));
                }

                // Second ellipse – semi‑transparent blue, overlapping the first
                using (SolidBrush blueBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                {
                    graphics.FillEllipse(blueBrush, new RectangleF(150, 80, 200, 150));
                }
            }

            // Save the bitmap as PNG using the Aspose.Drawing ImageFormat
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Verify that the file was created and has the expected dimensions
        try
        {
            using (Bitmap result = new Bitmap(outputFile))
            {
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
                Console.WriteLine($"Dimensions: {result.Width}x{result.Height} pixels.");
                // Simple pixel check: sample the centre of the overlapping area
                Color sample = result.GetPixel(200, 115);
                Console.WriteLine($"Sample pixel at (200,115): A={sample.A}, R={sample.R}, G={sample.G}, B={sample.B}");
            }
        }
        catch (Exception ex)
        {
            // Propagate any verification errors – do not swallow them
            Console.Error.WriteLine($"Verification failed: {ex.Message}");
            throw;
        }
    }
}
