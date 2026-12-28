using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputFile = "ellipse_gradient.png";

        try
        {
            // Create a bitmap to hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Define the rectangle that bounds the ellipse
                    var ellipseRect = new RectangleF(50, 30, width - 100, height - 60);

                    // Create a linear gradient brush from blue to red
                    using (var gradientBrush = new LinearGradientBrush(
                        ellipseRect,
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the ellipse with the gradient brush
                        graphics.FillEllipse(gradientBrush, ellipseRect);
                    }

                    // Draw an outline around the ellipse
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawEllipse(pen, ellipseRect);
                    }
                }

                // Save the bitmap as a PNG file
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
