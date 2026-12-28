using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            const int width = 400;
            const int height = 200;

            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Define the rectangle area for the rounded shape
                    var rect = new Rectangle(20, 20, width - 40, height - 40);
                    float cornerRadius = 30f;

                    // Build a rounded rectangle path
                    using (var path = new GraphicsPath())
                    {
                        AddRoundedRectangle(path, rect, cornerRadius);

                        // Gradient brush for filling
                        using (var brush = new LinearGradientBrush(
                                   rect,
                                   Color.CornflowerBlue,
                                   Color.LightCoral,
                                   LinearGradientMode.ForwardDiagonal))
                        {
                            graphics.FillPath(brush, path);
                        }

                        // Optional outline
                        using (var pen = new Pen(Color.DarkSlateGray, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gradient_rounded_rect.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    // Helper to create a rounded rectangle path
    private static void AddRoundedRectangle(GraphicsPath path, Rectangle bounds, float radius)
    {
        // Clamp radius to half of the smallest side
        float diameter = radius * 2f;
        if (diameter > bounds.Width) radius = bounds.Width / 2f;
        if (diameter > bounds.Height) radius = bounds.Height / 2f;
        diameter = radius * 2f;

        float x = bounds.X;
        float y = bounds.Y;
        float w = bounds.Width;
        float h = bounds.Height;

        // Top-left corner
        path.AddArc(x, y, diameter, diameter, 180, 90);
        // Top edge
        path.AddLine(x + radius, y, x + w - radius, y);
        // Top-right corner
        path.AddArc(x + w - diameter, y, diameter, diameter, 270, 90);
        // Right edge
        path.AddLine(x + w, y + radius, x + w, y + h - radius);
        // Bottom-right corner
        path.AddArc(x + w - diameter, y + h - diameter, diameter, diameter, 0, 90);
        // Bottom edge
        path.AddLine(x + w - radius, y + h, x + radius, y + h);
        // Bottom-left corner
        path.AddArc(x, y + h - diameter, diameter, diameter, 90, 90);
        // Left edge
        path.AddLine(x, y + h - radius, x, y + radius);
        path.CloseFigure();
    }
}
