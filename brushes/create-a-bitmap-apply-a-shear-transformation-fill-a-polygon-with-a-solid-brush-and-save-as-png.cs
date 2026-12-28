using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            const int width = 400;
            const int height = 300;

            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Apply a shear (skew) transformation
                    using (var shearMatrix = new Matrix())
                    {
                        shearMatrix.Shear(0.5f, 0.0f);
                        graphics.Transform = shearMatrix;

                        // Define polygon vertices
                        PointF[] polygonPoints = new PointF[]
                        {
                            new PointF(50, 50),
                            new PointF(200, 30),
                            new PointF(350, 80),
                            new PointF(300, 200),
                            new PointF(120, 250)
                        };

                        // Fill the polygon with a solid brush
                        using (var fillBrush = new SolidBrush(Color.FromArgb(255, 100, 150, 200)))
                        {
                            graphics.FillPolygon(fillBrush, polygonPoints);
                        }

                        // Draw the polygon outline
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPolygon(outlinePen, polygonPoints);
                        }
                    }
                }

                // Save the result as PNG
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sheared_polygon.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
