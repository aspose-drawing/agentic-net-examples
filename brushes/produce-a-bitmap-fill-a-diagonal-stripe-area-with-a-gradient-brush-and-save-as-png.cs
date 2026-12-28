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
        const string outputPath = "diagonal_gradient.png";

        try
        {
            // Create a new bitmap with a white background
            using (var bitmap = new Bitmap(width, height))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);

                    // Define the diagonal stripe as a diamond shape
                    using (var stripePath = new GraphicsPath())
                    {
                        stripePath.AddPolygon(new[]
                        {
                            new PointF(0, height / 2f),
                            new PointF(width / 2f, 0),
                            new PointF(width, height / 2f),
                            new PointF(width / 2f, height)
                        });

                        // Create a linear gradient brush that runs from top‑left to bottom‑right
                        using (var gradientBrush = new LinearGradientBrush(
                            new RectangleF(0, 0, width, height),
                            Color.FromArgb(255, 70, 130, 180),   // SteelBlue
                            Color.FromArgb(255, 255, 165, 0),    // Orange
                            LinearGradientMode.ForwardDiagonal))
                        {
                            // Fill the diagonal stripe with the gradient
                            graphics.FillPath(gradientBrush, stripePath);
                        }

                        // Optionally draw a thin border around the stripe for visual clarity
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen, stripePath);
                        }
                    }
                }

                // Save the bitmap as PNG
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
