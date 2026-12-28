using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 800;
        const int height = 600;
        const int circleCount = 5;
        const int maxRadius = 250;
        const int centerX = width / 2;
        const int centerY = height / 2;

        string outputPath = "circles.png";

        try
        {
            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object for drawing.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Draw circles from largest to smallest.
                    for (int i = 0; i < circleCount; i++)
                    {
                        // Compute radius for this circle.
                        int radius = maxRadius - i * (maxRadius / circleCount);
                        var rect = new RectangleF(
                            centerX - radius,
                            centerY - radius,
                            radius * 2,
                            radius * 2);

                        // Build a path that represents the circle.
                        using (var path = new GraphicsPath())
                        {
                            path.AddEllipse(rect);

                            // Create a PathGradientBrush that fills the circle.
                            using (var brush = new PathGradientBrush(path))
                            {
                                // Center color – a bright hue that changes per circle.
                                brush.CenterColor = Color.FromArgb(
                                    255,
                                    255 - i * 40,   // Red component decreases.
                                    100 + i * 30,   // Green component increases.
                                    150 + i * 20);  // Blue component increases.

                                // Surround color – a darker version of the center.
                                brush.SurroundColors = new Color[]
                                {
                                    Color.FromArgb(
                                        255,
                                        Math.Max(0, brush.CenterColor.R - 80),
                                        Math.Max(0, brush.CenterColor.G - 80),
                                        Math.Max(0, brush.CenterColor.B - 80))
                                };

                                // Fill the ellipse with the gradient brush.
                                graphics.FillEllipse(brush, rect);
                            }
                        }
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created successfully.
            if (System.IO.File.Exists(outputPath))
            {
                var fileInfo = new System.IO.FileInfo(outputPath);
                if (fileInfo.Length > 0)
                {
                    Console.WriteLine($"Image successfully saved to '{outputPath}' ({fileInfo.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine($"Error: The file '{outputPath}' was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Error: The file '{outputPath}' was not created.");
            }
        }
        catch (Exception ex)
        {
            // Report unexpected errors.
            Console.Error.WriteLine("An unexpected error occurred:");
            Console.Error.WriteLine(ex);
        }
    }
}
