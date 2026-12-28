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
        const int circleDiameter = 300;
        string outputPath = Path.Combine(Environment.CurrentDirectory, "circle_gradient.png");

        try
        {
            // Create a bitmap canvas.
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            // Obtain a Graphics object for drawing.
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);

                // Define the bounding rectangle for the circle.
                int circleX = (width - circleDiameter) / 2;
                int circleY = (height - circleDiameter) / 2;
                var circleRect = new Rectangle(circleX, circleY, circleDiameter, circleDiameter);

                // Build a path representing the circle.
                using (var circlePath = new GraphicsPath())
                {
                    circlePath.AddEllipse(circleRect);

                    // Fill the circle with a gradient brush.
                    using (var gradientBrush = new PathGradientBrush(circlePath))
                    {
                        gradientBrush.CenterColor = Color.Yellow;
                        gradientBrush.SurroundColors = new[] { Color.Red };
                        gradientBrush.FocusScales = new PointF(0.9f, 0.9f);
                        graphics.FillPath(gradientBrush, circlePath);
                    }

                    // Draw a thin outline around the circle.
                    using (var outlinePen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPath(outlinePen, circlePath);
                    }
                }

                // Save the image as PNG.
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
