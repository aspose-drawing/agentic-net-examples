using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 300;
        const float rotationDegrees = 45f;
        const float cornerRadius = 30f;
        const string outputFile = "rotated_rounded_rect.png";

        try
        {
            // Create a bitmap and obtain a graphics object
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Clear background and set high‑quality rendering
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Rotate coordinate system around the image centre
                graphics.TranslateTransform(width / 2f, height / 2f);
                graphics.RotateTransform(rotationDegrees);
                graphics.TranslateTransform(-width / 2f, -height / 2f);

                // Define the rectangle for the rounded shape
                var rect = new RectangleF(50, 50, 200, 200);

                // Build the rounded‑rectangle path
                using (var path = new GraphicsPath())
                {
                    path.AddArc(rect.X, rect.Y, cornerRadius, cornerRadius, 180, 90);
                    path.AddLine(rect.X + cornerRadius, rect.Y, rect.Right - cornerRadius, rect.Y);
                    path.AddArc(rect.Right - cornerRadius, rect.Y, cornerRadius, cornerRadius, 270, 90);
                    path.AddLine(rect.Right, rect.Y + cornerRadius, rect.Right, rect.Bottom - cornerRadius);
                    path.AddArc(rect.Right - cornerRadius, rect.Bottom - cornerRadius, cornerRadius, cornerRadius, 0, 90);
                    path.AddLine(rect.Right - cornerRadius, rect.Bottom, rect.X + cornerRadius, rect.Bottom);
                    path.AddArc(rect.X, rect.Bottom - cornerRadius, cornerRadius, cornerRadius, 90, 90);
                    path.AddLine(rect.X, rect.Bottom - cornerRadius, rect.X, rect.Y + cornerRadius);
                    path.CloseFigure();

                    // Fill the path with a solid brush
                    using (var brush = new SolidBrush(Color.CornflowerBlue))
                    {
                        graphics.FillPath(brush, path);
                    }
                }

                // Save the result as PNG
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Image saved successfully to '{outputFile}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
