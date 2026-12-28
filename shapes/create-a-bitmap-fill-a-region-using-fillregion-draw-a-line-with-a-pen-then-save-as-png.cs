using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define image size
            const int width = 200;
            const int height = 200;

            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Define a rectangular region to fill
                    var fillRect = new Rectangle(20, 20, 160, 120);
                    using (var region = new Region(fillRect))
                    using (var brush = new SolidBrush(Color.LightBlue))
                    {
                        // Fill the region
                        graphics.FillRegion(brush, region);
                    }

                    // Draw a diagonal line across the image
                    using (var pen = new Pen(Color.DarkRed, 3))
                    {
                        graphics.DrawLine(pen, new Point(0, 0), new Point(width - 1, height - 1));
                    }
                }

                // Prepare output path (relative to current directory)
                string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);

                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
