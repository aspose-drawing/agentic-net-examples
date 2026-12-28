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
        const string outputPath = "gradient_path.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (Bitmap bitmap = new Bitmap(width, height))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                // Clear background to white.
                graphics.Clear(Color.White);

                // Define a star-shaped path.
                using (GraphicsPath starPath = new GraphicsPath())
                {
                    PointF[] points = new PointF[]
                    {
                        new PointF(width * 0.5f, height * 0.1f),
                        new PointF(width * 0.61f, height * 0.35f),
                        new PointF(width * 0.9f, height * 0.35f),
                        new PointF(width * 0.68f, height * 0.55f),
                        new PointF(width * 0.79f, height * 0.9f),
                        new PointF(width * 0.5f, height * 0.7f),
                        new PointF(width * 0.21f, height * 0.9f),
                        new PointF(width * 0.32f, height * 0.55f),
                        new PointF(width * 0.1f, height * 0.35f),
                        new PointF(width * 0.39f, height * 0.35f)
                    };
                    starPath.AddPolygon(points);

                    // Create a linear gradient brush that spans the whole bitmap.
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        new RectangleF(0, 0, width, height),
                        Color.Blue,
                        Color.Red,
                        LinearGradientMode.ForwardDiagonal))
                    {
                        // Fill the star shape with the gradient.
                        graphics.FillPath(gradientBrush, starPath);
                    }

                    // Optionally draw the outline of the star.
                    using (Pen outlinePen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPath(outlinePen, starPath);
                    }
                }

                // Save the bitmap as a PNG file.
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
