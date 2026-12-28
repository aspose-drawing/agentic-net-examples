using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int canvasWidth = 400;
        const int canvasHeight = 300;
        const int translateX = 50;
        const int translateY = 30;
        const int rectX = 0;
        const int rectY = 0;
        const int rectWidth = 200;
        const int rectHeight = 150;
        const int cornerRadius = 30;
        const string outputFile = "rounded_rectangle.png";

        try
        {
            // Create a bitmap that will serve as the drawing surface.
            using (var bitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                // Obtain a Graphics object from the bitmap.
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: improve the visual quality.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Apply a translation transform.
                    graphics.TranslateTransform(translateX, translateY);

                    // Build a GraphicsPath that represents a rounded rectangle.
                    using (var path = new GraphicsPath())
                    {
                        // Ensure the radius does not exceed half of the rectangle's dimensions.
                        int radius = Math.Min(cornerRadius, Math.Min(rectWidth, rectHeight) / 2);
                        int diameter = radius * 2;

                        // Top-left corner arc.
                        path.AddArc(rectX, rectY, diameter, diameter, 180, 90);
                        // Top edge.
                        path.AddLine(rectX + radius, rectY, rectX + rectWidth - radius, rectY);
                        // Top-right corner arc.
                        path.AddArc(rectX + rectWidth - diameter, rectY, diameter, diameter, 270, 90);
                        // Right edge.
                        path.AddLine(rectX + rectWidth, rectY + radius, rectX + rectWidth, rectY + rectHeight - radius);
                        // Bottom-right corner arc.
                        path.AddArc(rectX + rectWidth - diameter, rectY + rectHeight - diameter, diameter, diameter, 0, 90);
                        // Bottom edge.
                        path.AddLine(rectX + rectWidth - radius, rectY + rectHeight, rectX + radius, rectY + rectHeight);
                        // Bottom-left corner arc.
                        path.AddArc(rectX, rectY + rectHeight - diameter, diameter, diameter, 90, 90);
                        // Left edge.
                        path.AddLine(rectX, rectY + rectHeight - radius, rectX, rectY + radius);
                        // Close the figure.
                        path.CloseFigure();

                        // Fill the rounded rectangle with a solid brush.
                        using (var brush = new SolidBrush(Color.CornflowerBlue))
                        {
                            graphics.FillPath(brush, path);
                        }
                    }

                    // Save the bitmap as a PNG file.
                    bitmap.Save(outputFile, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to '{outputFile}'.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
