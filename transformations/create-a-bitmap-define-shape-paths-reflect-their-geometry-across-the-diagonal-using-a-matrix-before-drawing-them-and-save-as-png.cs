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
        const string outputFile = "reflected_shapes.png";

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Define original geometry using a GraphicsPath
                    using (var originalPath = new GraphicsPath())
                    {
                        // Rectangle
                        originalPath.AddRectangle(new Rectangle(50, 50, 100, 150));

                        // Ellipse
                        originalPath.AddEllipse(new Rectangle(200, 50, 120, 80));

                        // Triangle (polygon)
                        Point[] triangle = {
                            new Point(150, 200),
                            new Point(250, 250),
                            new Point(200, 300)
                        };
                        originalPath.AddPolygon(triangle);

                        // Draw original shapes
                        using (var originalPen = new Pen(Color.Blue, 2))
                        using (var originalBrush = new SolidBrush(Color.FromArgb(80, Color.Blue)))
                        {
                            graphics.FillPath(originalBrush, originalPath);
                            graphics.DrawPath(originalPen, originalPath);
                        }

                        // Create a matrix that reflects across the diagonal y = x
                        // The matrix [0 1 0; 1 0 0; 0 0 1] swaps X and Y coordinates.
                        using (var reflectMatrix = new Matrix(0, 1, 1, 0, 0, 0))
                        {
                            // Clone the original path and apply the reflection
                            using (var reflectedPath = (GraphicsPath)originalPath.Clone())
                            {
                                reflectedPath.Transform(reflectMatrix);

                                // Draw reflected shapes
                                using (var reflectedPen = new Pen(Color.Red, 2))
                                using (var reflectedBrush = new SolidBrush(Color.FromArgb(80, Color.Red)))
                                {
                                    graphics.FillPath(reflectedBrush, reflectedPath);
                                    graphics.DrawPath(reflectedPen, reflectedPath);
                                }
                            }
                        }
                    }
                }

                // Save the result as PNG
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
