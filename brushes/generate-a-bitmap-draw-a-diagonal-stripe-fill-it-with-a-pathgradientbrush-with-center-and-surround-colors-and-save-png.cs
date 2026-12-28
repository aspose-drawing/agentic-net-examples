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
        const string outputFile = "diagonal_stripe.png";

        try
        {
            // Create a bitmap with 32‑bpp ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background with white
                    graphics.Clear(Color.White);

                    // Define the four points of a diagonal stripe (a parallelogram)
                    Point[] stripePoints = new Point[]
                    {
                        new Point(0, height / 4),               // left‑mid
                        new Point(width / 4, 0),                // top‑left
                        new Point(width, height * 3 / 4),       // right‑mid
                        new Point(width * 3 / 4, height)        // bottom‑right
                    };

                    // Create a path that represents the stripe
                    using (var stripePath = new GraphicsPath())
                    {
                        stripePath.AddPolygon(stripePoints);

                        // Create a PathGradientBrush that fills the stripe
                        using (var gradientBrush = new PathGradientBrush(stripePoints))
                        {
                            // Center color (inside the stripe)
                            gradientBrush.CenterColor = Color.Yellow;

                            // Surround color(s) – one color per point
                            gradientBrush.SurroundColors = new Color[] { Color.Red };

                            // Optionally adjust the center point for a nicer effect
                            gradientBrush.CenterPoint = new PointF(width / 2f, height / 2f);

                            // Fill the stripe with the gradient brush
                            graphics.FillPath(gradientBrush, stripePath);
                        }

                        // Draw an outline around the stripe
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(outlinePen, stripePath);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report the error and rethrow
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
