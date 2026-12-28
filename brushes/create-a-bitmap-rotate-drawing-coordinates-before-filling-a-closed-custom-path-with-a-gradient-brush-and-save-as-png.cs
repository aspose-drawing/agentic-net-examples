using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "rotated_path.png");

        try
        {
            // Create a bitmap with 32‑bit ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Rotate the coordinate system around the centre of the image
                    var matrix = new Matrix();
                    matrix.Translate(width / 2f, height / 2f);
                    matrix.Rotate(45f); // rotate 45 degrees
                    matrix.Translate(-width / 2f, -height / 2f);
                    graphics.Transform = matrix;

                    // Define a custom closed path (a simple five‑point star)
                    using (var path = new GraphicsPath())
                    {
                        PointF[] starPoints = new PointF[]
                        {
                            new PointF(200, 50),
                            new PointF(240, 150),
                            new PointF(350, 150),
                            new PointF(260, 220),
                            new PointF(300, 330),
                            new PointF(200, 260),
                            new PointF(100, 330),
                            new PointF(140, 220),
                            new PointF(50, 150),
                            new PointF(160, 150)
                        };
                        path.AddPolygon(starPoints); // automatically closes the shape

                        // Create a linear gradient brush that spans the whole bitmap
                        using (var brush = new LinearGradientBrush(
                            new RectangleF(0, 0, width, height),
                            Color.Blue,
                            Color.Red,
                            LinearGradientMode.ForwardDiagonal))
                        {
                            // Fill the custom path with the gradient
                            graphics.FillPath(brush, path);
                        }

                        // Optional: draw the outline of the path
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero code
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
