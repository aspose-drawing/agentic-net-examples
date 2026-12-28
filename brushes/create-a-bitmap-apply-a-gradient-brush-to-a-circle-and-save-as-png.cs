using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define image dimensions
        const int width = 400;
        const int height = 400;

        // Output file path (relative to the current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gradient_circle.png");

        // Create a bitmap and obtain a graphics object for drawing
        using (Bitmap bitmap = new Bitmap(width, height))
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            // Fill background with white
            graphics.Clear(Color.White);

            // Define the bounding rectangle for the circle
            RectangleF circleRect = new RectangleF(50, 50, width - 100, height - 100);

            // Create a linear gradient brush that transitions from Red to Blue diagonally
            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                       circleRect,
                       Color.Red,
                       Color.Blue,
                       LinearGradientMode.ForwardDiagonal))
            {
                // Fill the ellipse (circle) with the gradient brush
                graphics.FillEllipse(gradientBrush, circleRect);
            }

            // Save the bitmap as a PNG file
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Gradient circle saved successfully to: {outputPath}");
    }
}
