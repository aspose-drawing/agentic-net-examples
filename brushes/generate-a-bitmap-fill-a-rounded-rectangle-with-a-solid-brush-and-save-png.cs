using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 200;
        const int height = 200;
        const float cornerRadius = 30f;
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "rounded_rectangle.png");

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

                    // Define the rectangle area for the rounded rectangle
                    var rect = new RectangleF(10, 10, width - 20, height - 20);

                    // Build a path that represents a rounded rectangle
                    using (var path = new GraphicsPath())
                    {
                        AddRoundedRectangle(path, rect, cornerRadius);

                        // Fill the rounded rectangle with a solid brush
                        using (var fillBrush = new SolidBrush(Color.CornflowerBlue))
                        {
                            graphics.FillPath(fillBrush, path);
                        }

                        // Draw the outline of the rounded rectangle
                        using (var outlinePen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(outlinePen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created
            if (File.Exists(outputFile))
                Console.WriteLine($"Image successfully saved to: {outputFile}");
            else
                Console.Error.WriteLine("Failed to create the output image file.");
        }
        catch (Exception ex)
        {
            // Report any errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Adds a rounded rectangle to the supplied GraphicsPath.
    /// </summary>
    /// <param name="path">The GraphicsPath to populate.</param>
    /// <param name="rect">The bounding rectangle.</param>
    /// <param name="radius">The corner radius.</param>
    private static void AddRoundedRectangle(GraphicsPath path, RectangleF rect, float radius)
    {
        if (radius <= 0f)
        {
            // No rounding needed; add a simple rectangle
            path.AddRectangle(rect);
            return;
        }

        float diameter = radius * 2f;
        // Ensure the radius does not exceed half the width/height
        if (diameter > rect.Width) diameter = rect.Width;
        if (diameter > rect.Height) diameter = rect.Height;
        radius = diameter / 2f;

        // Top-left arc
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        // Top-right arc
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        // Bottom-right arc
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        // Bottom-left arc
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        // Close the figure to complete the shape
        path.CloseFigure();
    }
}
