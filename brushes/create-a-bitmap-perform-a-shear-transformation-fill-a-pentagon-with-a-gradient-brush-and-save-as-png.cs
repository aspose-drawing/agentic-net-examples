using System;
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
            const int height = 400;

            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Apply a shear transformation
                    using (var shearMatrix = new Matrix())
                    {
                        // Shear horizontally by 0.5 (approx 45 degrees), no vertical shear
                        shearMatrix.Shear(0.5f, 0f);
                        graphics.Transform = shearMatrix;
                    }

                    // Define pentagon vertices
                    PointF[] pentagon = new PointF[5];
                    float cx = width / 2f;
                    float cy = height / 2f;
                    float radius = 120f;
                    for (int i = 0; i < 5; i++)
                    {
                        double angle = -Math.PI / 2 + i * 2 * Math.PI / 5; // start at top
                        pentagon[i] = new PointF(
                            cx + (float)(radius * Math.Cos(angle)),
                            cy + (float)(radius * Math.Sin(angle))
                        );
                    }

                    // Gradient brush covering the pentagon area
                    var gradientRect = new RectangleF(cx - radius, cy - radius, radius * 2, radius * 2);
                    using (var gradientBrush = new LinearGradientBrush(
                        gradientRect,
                        Color.Blue,
                        Color.Yellow,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillPolygon(gradientBrush, pentagon);
                    }

                    // Reset transformation to draw the outline without shear
                    graphics.ResetTransform();

                    // Draw pentagon outline
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPolygon(pen, pentagon);
                    }
                }

                // Save the result as PNG
                string outputPath = System.IO.Path.Combine(Environment.CurrentDirectory, "pentagon_shear.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
