using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static int Main()
    {
        try
        {
            const int width = 400;
            const int height = 200;

            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background.
                    graphics.Clear(Color.White);

                    // Define a clipping rectangle.
                    var clipRect = new Rectangle(50, 50, 300, 100);
                    using (var clipRegion = new Region(clipRect))
                    {
                        // Apply the clipping region.
                        graphics.SetClip(clipRegion, CombineMode.Replace);
                    }

                    // Prepare the font and brush.
                    var fontFamily = new FontFamily("Arial");
                    using (var font = new Font(fontFamily, 36, FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(Color.DarkBlue))
                    {
                        // Draw text – only the part inside the clipping region will be visible.
                        graphics.DrawString("Hello, Aspose.Drawing!", font, brush, new PointF(20, 20));
                    }

                    // Reset clipping to draw a visual border around the clip area.
                    graphics.ResetClip();
                    using (var pen = new Pen(Color.Red, 2))
                    {
                        graphics.DrawRectangle(pen, clipRect);
                    }

                    // Save the bitmap as PNG.
                    string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");
                    bitmap.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Image successfully saved to: {outputPath}");
                }
            }

            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any error and exit with a non‑zero code.
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
