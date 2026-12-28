using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file paths relative to the current directory
        string baseDir = Directory.GetCurrentDirectory();
        string inputPath = Path.Combine(baseDir, "input.bmp");
        string outputPath = Path.Combine(baseDir, "rotated_polygon.png");

        try
        {
            // -------------------------------------------------
            // 1. Create a simple input image (white background)
            // -------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                }

                // Save the bitmap as BMP (any format works for the demo)
                bitmap.Save(inputPath, ImageFormat.Bmp);
            }

            Console.WriteLine($"Input image created at: {inputPath}");

            // -------------------------------------------------
            // 2. Load the image, rotate coordinates, draw polygon
            // -------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Set high quality rendering (optional but nice)
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Move origin to the center of the image
                    graphics.TranslateTransform(image.Width / 2f, image.Height / 2f);
                    // Rotate 90 degrees clockwise (positive angle rotates clockwise in GDI+)
                    graphics.RotateTransform(90f);
                    // Move origin back
                    graphics.TranslateTransform(-image.Width / 2f, -image.Height / 2f);

                    // Define a polygon (a simple triangle) in image coordinates
                    var points = new[]
                    {
                        new PointF(50, 150),
                        new PointF(150, 150),
                        new PointF(100, 50)
                    };

                    // Draw the polygon outline
                    graphics.DrawPolygon(Pens.Blue, points);
                    // Fill the polygon
                    graphics.FillPolygon(Brushes.Blue, points);
                }

                // -------------------------------------------------
                // 3. Save the result as PNG
                // -------------------------------------------------
                image.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Output image saved at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
