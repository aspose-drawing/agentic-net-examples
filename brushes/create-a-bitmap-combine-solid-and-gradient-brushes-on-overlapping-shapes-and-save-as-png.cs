using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const string outputPath = "combined_brushes.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill the background with white.
                    graphics.Clear(Color.White);

                    // ---- Solid brush rectangle ----
                    // Create a semi‑transparent solid brush.
                    using (var solidBrush = new SolidBrush(Color.FromArgb(180, Color.LightBlue)))
                    {
                        var rect = new Rectangle(50, 50, 200, 150);
                        graphics.FillRectangle(solidBrush, rect);
                    }

                    // ---- Linear gradient brush ellipse (overlapping) ----
                    var ellipseRect = new RectangleF(150, 100, 200, 150);
                    using (var gradientBrush = new LinearGradientBrush(
                        ellipseRect,
                        Color.FromArgb(200, Color.OrangeRed),
                        Color.FromArgb(0, Color.Yellow),
                        LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillEllipse(gradientBrush, ellipseRect);
                    }

                    // Optional: draw outlines to visualize the shapes.
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawRectangle(pen, new Rectangle(50, 50, 200, 150));
                        graphics.DrawEllipse(pen, ellipseRect);
                    }
                }

                // Save the resulting image as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
        }
    }
}
