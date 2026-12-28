using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        // Define file paths relative to the current working directory
        string baseDir = Directory.GetCurrentDirectory();
        string bmpPath = Path.Combine(baseDir, "sample.bmp");
        string pngPath = Path.Combine(baseDir, "result.png");

        try
        {
            // -------------------------------------------------
            // 1. Create a simple BMP image to serve as input
            // -------------------------------------------------
            using (var bmp = new Bitmap(200, 100))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    // Fill background
                    g.Clear(Color.LightBlue);

                    // Draw a border rectangle
                    using (var borderPen = new Pen(Color.DarkBlue, 2))
                    {
                        g.DrawRectangle(borderPen, 10, 10, 180, 80);
                    }
                }

                // Save the BMP file
                bmp.Save(bmpPath, ImageFormat.Bmp);
            }

            // -------------------------------------------------
            // 2. Load the BMP, render text, draw a line, save as PNG
            // -------------------------------------------------
            using (var image = new Bitmap(bmpPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Render text
                    using (var font = new Font("Arial", 16, FontStyle.Bold))
                    using (var textBrush = new SolidBrush(Color.Black))
                    {
                        graphics.DrawString("Hello Aspose!", font, textBrush, new PointF(20, 35));
                    }

                    // Draw a diagonal line
                    using (var linePen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawLine(linePen, new Point(0, 0), new Point(image.Width - 1, image.Height - 1));
                    }
                }

                // Save the modified image as PNG
                image.Save(pngPath, ImageFormat.Png);
            }

            Console.WriteLine($"PNG image successfully created at: {pngPath}");
        }
        catch (Exception ex)
        {
            // Report any errors without swallowing them
            Console.Error.WriteLine("An error occurred while processing the image:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
