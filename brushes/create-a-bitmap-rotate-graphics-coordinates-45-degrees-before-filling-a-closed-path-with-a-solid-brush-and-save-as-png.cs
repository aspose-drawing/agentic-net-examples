using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputFile = "rotated_shape.png";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve rendering quality
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Move origin to centre, rotate, then move back
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45f);
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Define a closed triangular path
                    using (var triangle = new GraphicsPath())
                    {
                        triangle.AddPolygon(new[]
                        {
                            new PointF(50f, 150f),
                            new PointF(150f, 150f),
                            new PointF(100f, 50f)
                        });

                        // Fill the path with a solid brush
                        using (var brush = new SolidBrush(Color.CornflowerBlue))
                        {
                            graphics.FillPath(brush, triangle);
                        }
                    }

                    // Save the result as PNG
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
