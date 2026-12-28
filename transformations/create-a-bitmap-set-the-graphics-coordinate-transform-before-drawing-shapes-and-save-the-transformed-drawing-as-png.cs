using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputPath = "transformed.png";

        try
        {
            // Create a blank bitmap.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background.
                    graphics.Clear(Color.White);

                    // Set up a transformation:
                    // 1. Move origin to the centre of the image.
                    // 2. Rotate 45 degrees.
                    // 3. Scale to 50% on both axes.
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45f);
                    graphics.ScaleTransform(0.5f, 0.5f);

                    // After the transform, draw a rectangle centred at the origin.
                    using (var rectPen = new Pen(Color.Red, 3))
                    {
                        // Rectangle of size 200x100 centred at (0,0) before transform.
                        graphics.DrawRectangle(rectPen, -100, -50, 200, 100);
                    }

                    // Draw an ellipse that fits inside the same rectangle.
                    using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        graphics.FillEllipse(ellipseBrush, -100, -50, 200, 100);
                    }
                }

                // Save the transformed drawing as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image saved successfully to '{outputPath}'.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the transformed image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
