using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const string outputPath = "rotated_gradient_path.png";

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Move origin to center, rotate, then move back
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(45f); // rotate 45 degrees
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Define a complex closed path (a 5‑point star)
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

                    using (var path = new GraphicsPath())
                    {
                        path.AddPolygon(starPoints);
                        path.CloseFigure();

                        // Create a PathGradientBrush that fills the star with a radial gradient
                        using (var gradientBrush = new PathGradientBrush(path.PathPoints))
                        {
                            gradientBrush.CenterColor = Color.FromArgb(255, 255, 200, 0); // bright center
                            gradientBrush.SurroundColors = new[] { Color.FromArgb(255, 255, 0, 0) }; // red edge
                            gradientBrush.CenterPoint = new PointF(200, 200); // center of gradient

                            // Fill the path with the gradient brush
                            graphics.FillPath(gradientBrush, path);
                        }

                        // Optionally draw the outline
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
