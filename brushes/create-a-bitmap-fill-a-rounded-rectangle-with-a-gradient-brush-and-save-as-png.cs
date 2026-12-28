using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 300;
        const int cornerRadius = 40;
        const string outputFile = "rounded_gradient.png";

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Improve the quality of the drawing
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Define the rectangle that will contain the rounded rectangle
                    var rect = new Rectangle(20, 20, width - 40, height - 40);

                    // Build a path representing a rounded rectangle
                    using (var path = new GraphicsPath())
                    {
                        // Top-left corner
                        path.AddArc(rect.X, rect.Y, cornerRadius, cornerRadius, 180, 90);
                        // Top edge
                        path.AddLine(rect.X + cornerRadius, rect.Y, rect.Right - cornerRadius, rect.Y);
                        // Top-right corner
                        path.AddArc(rect.Right - cornerRadius, rect.Y, cornerRadius, cornerRadius, 270, 90);
                        // Right edge
                        path.AddLine(rect.Right, rect.Y + cornerRadius, rect.Right, rect.Bottom - cornerRadius);
                        // Bottom-right corner
                        path.AddArc(rect.Right - cornerRadius, rect.Bottom - cornerRadius, cornerRadius, cornerRadius, 0, 90);
                        // Bottom edge
                        path.AddLine(rect.Right - cornerRadius, rect.Bottom, rect.X + cornerRadius, rect.Bottom);
                        // Bottom-left corner
                        path.AddArc(rect.X, rect.Bottom - cornerRadius, cornerRadius, cornerRadius, 90, 90);
                        // Left edge
                        path.AddLine(rect.X, rect.Bottom - cornerRadius, rect.X, rect.Y + cornerRadius);
                        path.CloseFigure();

                        // Create a linear gradient brush that fills the shape
                        using (var brush = new LinearGradientBrush(
                            rect,
                            Color.FromArgb(255, 70, 130, 180), // SteelBlue
                            Color.FromArgb(255, 255, 165, 0),   // Orange
                            LinearGradientMode.ForwardDiagonal))
                        {
                            // Fill the rounded rectangle
                            graphics.FillPath(brush, path);
                        }

                        // Draw a thin border around the shape
                        using (var pen = new Pen(Color.DarkSlateGray, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred while creating the image: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
