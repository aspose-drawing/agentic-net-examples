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
        const int height = 200;
        const float cornerRadius = 30f;
        string outputFile = Path.Combine(Environment.CurrentDirectory, "rounded_rectangle.png");

        try
        {
            // Create a bitmap that will hold the drawing
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background
                    graphics.Clear(Color.White);

                    // Define the rectangle area
                    RectangleF rect = new RectangleF(20, 20, width - 40, height - 40);

                    // Build a rounded rectangle path
                    using (GraphicsPath path = CreateRoundedRectanglePath(rect, cornerRadius))
                    {
                        // Fill the rounded rectangle
                        using (SolidBrush brush = new SolidBrush(Color.CornflowerBlue))
                        {
                            graphics.FillPath(brush, path);
                        }

                        // Optionally draw the outline
                        using (Pen pen = new Pen(Color.DarkBlue, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            Console.WriteLine($"Rounded rectangle image saved successfully to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Report the error and rethrow
            Console.Error.WriteLine($"Error while creating the image: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }

    /// <summary>
    /// Creates a GraphicsPath representing a rectangle with rounded corners.
    /// </summary>
    /// <param name="rect">The bounding rectangle.</param>
    /// <param name="radius">The radius of the corner arcs.</param>
    /// <returns>A GraphicsPath containing the rounded rectangle.</returns>
    private static GraphicsPath CreateRoundedRectanglePath(RectangleF rect, float radius)
    {
        // Ensure the radius is not larger than half the width/height
        float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
        GraphicsPath path = new GraphicsPath();

        // Top-left arc
        path.AddArc(rect.X, rect.Y, 2 * r, 2 * r, 180, 90);
        // Top edge
        path.AddLine(rect.X + r, rect.Y, rect.Right - r, rect.Y);
        // Top-right arc
        path.AddArc(rect.Right - 2 * r, rect.Y, 2 * r, 2 * r, 270, 90);
        // Right edge
        path.AddLine(rect.Right, rect.Y + r, rect.Right, rect.Bottom - r);
        // Bottom-right arc
        path.AddArc(rect.Right - 2 * r, rect.Bottom - 2 * r, 2 * r, 2 * r, 0, 90);
        // Bottom edge
        path.AddLine(rect.Right - r, rect.Bottom, rect.X + r, rect.Bottom);
        // Bottom-left arc
        path.AddArc(rect.X, rect.Bottom - 2 * r, 2 * r, 2 * r, 90, 90);
        // Left edge
        path.AddLine(rect.X, rect.Bottom - r, rect.X, rect.Y + r);

        path.CloseFigure();
        return path;
    }
}
