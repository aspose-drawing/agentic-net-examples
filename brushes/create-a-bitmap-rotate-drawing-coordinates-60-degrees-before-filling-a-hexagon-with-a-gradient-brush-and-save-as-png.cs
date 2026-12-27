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
        const float rotationDegrees = 60f;
        const string outputFileName = "hexagon.png";

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Move origin to the centre, rotate, then move back
                    graphics.TranslateTransform(width / 2f, height / 2f);
                    graphics.RotateTransform(rotationDegrees);
                    graphics.TranslateTransform(-width / 2f, -height / 2f);

                    // Define a regular hexagon centred in the image
                    float radius = 120f;
                    PointF[] hexagonPoints = new PointF[6];
                    for (int i = 0; i < 6; i++)
                    {
                        double angleDeg = 60 * i - 30; // start at -30° so a flat side is on top
                        double angleRad = Math.PI * angleDeg / 180.0;
                        float x = width / 2f + radius * (float)Math.Cos(angleRad);
                        float y = height / 2f + radius * (float)Math.Sin(angleRad);
                        hexagonPoints[i] = new PointF(x, y);
                    }

                    // Build a path from the hexagon points
                    using (var hexPath = new GraphicsPath())
                    {
                        hexPath.AddPolygon(hexagonPoints);

                        // Create a gradient brush that fills the hexagon
                        using (var gradientBrush = new PathGradientBrush(hexagonPoints))
                        {
                            gradientBrush.CenterColor = Color.FromArgb(255, 255, 200, 0); // bright orange centre
                            gradientBrush.SurroundColors = new[] { Color.FromArgb(255, 0, 100, 200) }; // blue edges

                            // Fill the hexagon
                            graphics.FillPath(gradientBrush, hexPath);
                        }

                        // Optional: draw the outline
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(outlinePen, hexPath);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFileName, ImageFormat.Png);
                Console.WriteLine($"Hexagon image saved to '{Path.GetFullPath(outputFileName)}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
