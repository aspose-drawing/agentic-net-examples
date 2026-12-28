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
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "arc_example.png");

        try
        {
            // Create a bitmap with a supported pixel format (32bppPArgb is the default for Aspose.Drawing)
            using (var bitmap = new Bitmap(400, 300))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Ensure the compositing mode is SourceOver (default, but set explicitly)
                    graphics.CompositingMode = CompositingMode.SourceOver;

                    // Fill the entire bitmap with a solid white background
                    using (var backgroundBrush = new SolidBrush(Color.White))
                    {
                        graphics.FillRectangle(backgroundBrush, 0, 0, bitmap.Width, bitmap.Height);
                    }

                    // Fill an ellipse with a semi‑transparent blue brush
                    using (var semiTransparentBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        graphics.FillEllipse(semiTransparentBrush, 50, 50, 300, 200);
                    }

                    // Draw an arc over the same ellipse using a red pen
                    using (var pen = new Pen(Color.Red, 4))
                    {
                        // The arc will cover the top half of the ellipse (0° to 180°)
                        graphics.DrawArc(pen, new RectangleF(50, 50, 300, 200), 0, 180);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Error: The image file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them
            Console.Error.WriteLine($"Exception: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
