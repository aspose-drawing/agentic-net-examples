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
        const string outputFile = "pentagon.png";

        try
        {
            // Create a bitmap that will hold the drawing.
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white.
                    graphics.Clear(Color.White);

                    // Define the pentagon points (centered, regular).
                    PointF[] pentagon = new PointF[5];
                    float radius = Math.Min(width, height) * 0.35f;
                    float centerX = width / 2f;
                    float centerY = height / 2f;
                    for (int i = 0; i < 5; i++)
                    {
                        // Start at -90 degrees so the pentagon points upward.
                        double angle = -Math.PI / 2 + i * 2 * Math.PI / 5;
                        pentagon[i] = new PointF(
                            centerX + radius * (float)Math.Cos(angle),
                            centerY + radius * (float)Math.Sin(angle));
                    }

                    // Create a linear gradient brush that spans the whole bitmap.
                    using (var gradientBrush = new LinearGradientBrush(
                        new Rectangle(0, 0, width, height),
                        Color.FromArgb(255, 70, 130, 180),   // SteelBlue
                        Color.FromArgb(255, 255, 215, 0),    // Gold
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the pentagon with the gradient.
                        graphics.FillPolygon(gradientBrush, pentagon);
                    }

                    // Optional: draw the outline of the pentagon.
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPolygon(pen, pentagon);
                    }
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Pentagon image saved to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }
}
