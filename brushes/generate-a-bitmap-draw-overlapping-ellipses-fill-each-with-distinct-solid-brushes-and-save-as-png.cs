using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Define output file path relative to the current directory.
        string outputFile = Path.Combine(Environment.CurrentDirectory, "ellipses.png");

        // Ensure any previous file is removed to avoid confusion.
        if (File.Exists(outputFile))
            File.Delete(outputFile);

        // Create a bitmap with a 32‑bpp ARGB pixel format.
        using (Bitmap bitmap = new Bitmap(400, 300, PixelFormat.Format32bppArgb))
        {
            // Obtain a Graphics object for drawing.
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve rendering quality.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Create solid brushes with distinct colors.
                using (SolidBrush redBrush = new SolidBrush(Color.Red))
                using (SolidBrush greenBrush = new SolidBrush(Color.Green))
                using (SolidBrush blueBrush = new SolidBrush(Color.Blue))
                {
                    // Draw overlapping ellipses.
                    graphics.FillEllipse(redBrush, new RectangleF(50f, 50f, 200f, 150f));
                    graphics.FillEllipse(greenBrush, new RectangleF(150f, 80f, 200f, 150f));
                    graphics.FillEllipse(blueBrush, new RectangleF(100f, 130f, 200f, 150f));
                }
            }

            // Save the bitmap as a PNG file.
            bitmap.Save(outputFile, ImageFormat.Png);
        }

        // Verify that the file was created and report its size.
        if (File.Exists(outputFile))
        {
            FileInfo info = new FileInfo(outputFile);
            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            Console.WriteLine($"File size: {info.Length} bytes.");
        }
        else
        {
            // Do not silently ignore the failure.
            throw new InvalidOperationException($"Failed to create the image file at '{outputFile}'.");
        }
    }
}
