using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.png";
        const string outputPath = "result.bmp";

        try
        {
            // -------------------------------------------------
            // 1. Create a simple PNG image to work with.
            // -------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Fill the background with light gray.
                using (var g = Graphics.FromImage(bitmap))
                using (var backgroundBrush = new SolidBrush(Color.LightGray))
                {
                    g.FillRectangle(backgroundBrush, 0, 0, width, height);
                }

                // Save as PNG – this will be the source image.
                bitmap.Save(inputPath, ImageFormat.Png);
            }

            // -------------------------------------------------
            // 2. Load the PNG image.
            // -------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                // Ensure we are working with a Bitmap (required for drawing).
                if (image is not Bitmap workingBitmap)
                {
                    throw new InvalidOperationException("Loaded image is not a bitmap.");
                }

                // -------------------------------------------------
                // 3. Perform drawing: fill an ellipse and draw an arc.
                // -------------------------------------------------
                using (var graphics = Graphics.FromImage(workingBitmap))
                {
                    // Fill an ellipse with a solid blue brush.
                    using (var blueBrush = new SolidBrush(Color.Blue))
                    {
                        var ellipseRect = new RectangleF(20, 20, 160, 120);
                        graphics.FillEllipse(blueBrush, ellipseRect);
                    }

                    // Draw an arc with a red pen.
                    using (var redPen = new Pen(Color.Red, 3))
                    {
                        var arcRect = new RectangleF(30, 30, 140, 100);
                        const float startAngle = 45f;   // degrees
                        const float sweepAngle = 270f;  // degrees
                        graphics.DrawArc(redPen, arcRect, startAngle, sweepAngle);
                    }
                }

                // -------------------------------------------------
                // 4. Save the modified image as BMP.
                // -------------------------------------------------
                image.Save(outputPath, ImageFormat.Bmp);
            }

            Console.WriteLine($"Processing completed successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
