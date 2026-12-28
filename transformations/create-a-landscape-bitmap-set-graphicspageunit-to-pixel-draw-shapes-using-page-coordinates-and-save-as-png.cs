using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        try
        {
            // Define bitmap size (landscape orientation)
            const int width = 800;
            const int height = 600;

            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Use pixel units for page coordinates
                graphics.PageUnit = GraphicsUnit.Pixel;

                // Optional: clear background to white
                graphics.Clear(Color.White);

                // Create pens and brushes that will be disposed after use
                using (var bluePen = new Pen(Color.Blue, 3))
                using (var blueBrush = new SolidBrush(Color.Blue))
                {
                    // Draw a rectangle (outline only)
                    graphics.DrawRectangle(bluePen, 50, 50, 300, 150);

                    // Fill an ellipse
                    graphics.FillEllipse(blueBrush, 400, 200, 250, 150);

                    // Draw a diagonal line across the bitmap
                    graphics.DrawLine(bluePen, 0, 0, width, height);
                }

                // Prepare output path (relative to the current directory)
                string outputFileName = "landscape.png";
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }

            // Success exit code
            return 0;
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.ToString());
            // Non‑zero exit code indicates failure
            return 1;
        }
    }
}
