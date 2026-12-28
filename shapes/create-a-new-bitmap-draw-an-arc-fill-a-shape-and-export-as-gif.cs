using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "arc_filled.gif");

        try
        {
            // Create a new bitmap with a transparent background
            using (Bitmap bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // High quality rendering options (optional but nice)
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.Transparent);

                    // Define a rectangle that will serve as the bounds for the filled shape and the arc
                    RectangleF shapeRect = new RectangleF(20, 20, 160, 160);

                    // Fill the shape (a solid ellipse) with a light blue brush
                    using (SolidBrush fillBrush = new SolidBrush(Color.LightBlue))
                    {
                        graphics.FillEllipse(fillBrush, shapeRect);
                    }

                    // Draw an arc over the same rectangle using a red pen
                    using (Pen arcPen = new Pen(Color.Red, 3))
                    {
                        // Start at 0 degrees, sweep 270 degrees clockwise
                        graphics.DrawArc(arcPen, shapeRect, 0, 270);
                    }
                }

                // Save the bitmap as a GIF image
                bitmap.Save(outputPath, ImageFormat.Gif);
            }

            // Verify that the file was created and has content
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"GIF image successfully created at: {outputPath}");
                    Console.WriteLine($"File size: {info.Length} bytes");
                }
                else
                {
                    Console.Error.WriteLine("Error: GIF file was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: GIF file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
