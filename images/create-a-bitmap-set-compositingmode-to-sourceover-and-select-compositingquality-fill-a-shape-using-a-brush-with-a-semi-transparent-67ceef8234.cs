using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputPath = "output.png";

        // Create a new bitmap with the desired size.
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object from the bitmap.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Set compositing mode to SourceOver (default) explicitly.
                graphics.CompositingMode = CompositingMode.SourceOver;

                // Choose a high compositing quality.
                graphics.CompositingQuality = CompositingQuality.HighQuality;

                // Optional: clear the background to a known color.
                graphics.Clear(Color.White);

                // Create a semi‑transparent brush (50 % opacity red).
                using (var brush = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
                {
                    // Fill an ellipse that fits inside the bitmap.
                    graphics.FillEllipse(brush, new Rectangle(20, 20, width - 40, height - 40));
                }
            }

            // Save the bitmap as a PNG file.
            bitmap.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Image successfully saved to \"{outputPath}\".");
        }
    }
}
