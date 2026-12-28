using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image size and output path (relative to the current directory)
        const int width = 400;
        const int height = 400;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "transformed_shapes.png");

        // Create a bitmap that will hold the drawing
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a Graphics object for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background with white color
                graphics.Clear(Color.White);

                // Enable high‑quality rendering
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // ------------------------------------------------------------
                // 1. Apply a coordinate transformation (translate, rotate, scale)
                // ------------------------------------------------------------
                // Move origin to the centre of the image
                graphics.TranslateTransform(width / 2f, height / 2f);
                // Rotate 45 degrees
                graphics.RotateTransform(45f);
                // Scale down to 50%
                graphics.ScaleTransform(0.5f, 0.5f);

                // ------------------------------------------------------------
                // 2. Draw a filled rectangle using the transformed coordinate system
                // ------------------------------------------------------------
                using (var rectBrush = new SolidBrush(Color.FromArgb(180, Color.CornflowerBlue)))
                using (var rectPen = new Pen(Color.DarkBlue, 3))
                {
                    // Rectangle centred at the transformed origin (0,0)
                    const int rectSize = 200;
                    var rect = new Rectangle(-rectSize / 2, -rectSize / 2, rectSize, rectSize);
                    graphics.FillRectangle(rectBrush, rect);
                    graphics.DrawRectangle(rectPen, rect);
                }

                // ------------------------------------------------------------
                // 3. Restore the original coordinate system for further drawing
                // ------------------------------------------------------------
                graphics.ResetTransform();

                // ------------------------------------------------------------
                // 4. Draw a triangle filled with a PathGradientBrush
                // ------------------------------------------------------------
                // Define triangle points
                Point[] trianglePoints = new Point[]
                {
                    new Point(width / 2, height / 4),
                    new Point(width / 4, 3 * height / 4),
                    new Point(3 * width / 4, 3 * height / 4)
                };

                // Create a PathGradientBrush based on the triangle
                using (var pathBrush = new PathGradientBrush(trianglePoints))
                {
                    // Set centre colour (bright) and surrounding colours (darker)
                    pathBrush.CenterColor = Color.Yellow;
                    pathBrush.SurroundColors = new Color[] { Color.OrangeRed };

                    // Optional: adjust the focus to make the gradient more interesting
                    pathBrush.FocusScales = new PointF(0.8f, 0.8f);

                    // Fill the triangle
                    using (var path = new GraphicsPath())
                    {
                        path.AddPolygon(trianglePoints);
                        graphics.FillPath(pathBrush, path);
                    }
                }

                // ------------------------------------------------------------
                // 5. Draw additional primitive shapes without transformation
                // ------------------------------------------------------------
                using (var pen = new Pen(Color.Green, 2))
                {
                    // Draw a diagonal line across the image
                    graphics.DrawLine(pen, 0, 0, width, height);
                }

                using (var ellipseBrush = new SolidBrush(Color.FromArgb(120, Color.Purple)))
                {
                    // Draw an ellipse at the bottom‑right corner
                    var ellipseRect = new Rectangle(width - 120, height - 80, 100, 60);
                    graphics.FillEllipse(ellipseBrush, ellipseRect);
                }
            }

            // Save the bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image successfully saved to: {outputPath}");
    }
}
