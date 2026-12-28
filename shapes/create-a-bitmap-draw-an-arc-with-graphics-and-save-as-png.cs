using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 200;
        string outputFileName = "arc.png";
        string outputPath = Path.Combine(Environment.CurrentDirectory, outputFileName);

        try
        {
            // Create a bitmap that will serve as the drawing surface
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve the visual quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Define a pen for drawing the arc
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        // Define the bounding rectangle of the ellipse from which the arc will be taken
                        var rect = new RectangleF(20, 20, width - 40, height - 40);

                        // Draw a half‑circle arc (0° to 180°)
                        graphics.DrawArc(pen, rect, 0f, 180f);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Arc image successfully saved to: {outputPath}");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors
            Console.Error.WriteLine("An error occurred while creating the arc image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
