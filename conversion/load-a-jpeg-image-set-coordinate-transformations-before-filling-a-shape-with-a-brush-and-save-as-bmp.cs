using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory
        string jpegPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.jpg");
        string bmpPath = Path.Combine(Directory.GetCurrentDirectory(), "output.bmp");

        // -----------------------------------------------------------------
        // Step 1: Create a simple JPEG image to work with (no external files)
        // -----------------------------------------------------------------
        using (var sourceBitmap = new Bitmap(200, 200))
        {
            using (var g = Graphics.FromImage(sourceBitmap))
            {
                // Fill background
                g.Clear(Color.LightGray);

                // Draw a blue ellipse for visual reference
                using (var pen = new Pen(Color.Blue, 5))
                {
                    g.DrawEllipse(pen, 20, 20, 160, 160);
                }
            }

            // Save as JPEG
            sourceBitmap.Save(jpegPath, ImageFormat.Jpeg);
        }

        // -----------------------------------------------------------------
        // Step 2: Load the JPEG, apply transformations, fill a shape, save BMP
        // -----------------------------------------------------------------
        // Load the JPEG image
        using (var image = Image.FromFile(jpegPath))
        {
            // Obtain a Graphics object for drawing onto the loaded image
            using (var graphics = Graphics.FromImage(image))
            {
                // Set up a series of coordinate transformations
                // 1) Translate the origin by (50, 50)
                graphics.TranslateTransform(50f, 50f);
                // 2) Rotate the coordinate system by 45 degrees
                graphics.RotateTransform(45f);
                // 3) Scale down to 50% in both dimensions
                graphics.ScaleTransform(0.5f, 0.5f);

                // Create a linear gradient brush (red to yellow, forward diagonal)
                var gradientRect = new Rectangle(0, 0, 100, 100);
                using (var brush = new LinearGradientBrush(
                    gradientRect,
                    Color.Red,
                    Color.Yellow,
                    LinearGradientMode.ForwardDiagonal))
                {
                    // Fill a rectangle using the transformed coordinate system
                    graphics.FillRectangle(brush, gradientRect);
                }
            }

            // Save the modified image as BMP
            image.Save(bmpPath, ImageFormat.Bmp);
        }

        Console.WriteLine($"JPEG created at: {jpegPath}");
        Console.WriteLine($"Transformed BMP saved at: {bmpPath}");
    }
}
