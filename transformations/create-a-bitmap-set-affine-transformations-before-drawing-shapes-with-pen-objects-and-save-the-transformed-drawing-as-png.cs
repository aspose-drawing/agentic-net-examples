using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        try
        {
            // Output file path
            string outputPath = Path.Combine(Environment.CurrentDirectory, "transformed.png");

            // Create a 400x400 ARGB bitmap
            using (var bitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);

                    // First shape with a transformed blue pen
                    using (var pen = new Pen(Color.Blue, 3f))
                    {
                        pen.RotateTransform(45f);
                        pen.ScaleTransform(1.5f, 1.5f);
                        pen.TranslateTransform(50f, 50f);
                        var rect = new Rectangle(50, 50, 200, 100);
                        graphics.DrawRectangle(pen, rect);
                    }

                    // Second shape with a sheared red pen
                    using (var redPen = new Pen(Color.Red, 2f))
                    {
                        redPen.ResetTransform();
                        using (var shearMatrix = new Matrix(1f, 0.3f, 0f, 1f, 0f, 0f))
                        {
                            redPen.Transform = shearMatrix;
                            var ellipseRect = new Rectangle(150, 200, 120, 80);
                            graphics.DrawEllipse(redPen, ellipseRect);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to: {outputPath}");
            }

            // Verify the saved image
            using (var loaded = new Bitmap(outputPath))
            {
                Console.WriteLine($"Verified saved image dimensions: {loaded.Width}x{loaded.Height}");
            }

            return 0; // success
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the transformed image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
