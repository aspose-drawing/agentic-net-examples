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
        const int height = 100;
        const int radius = 20;

        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "rounded_rect.png");

        try
        {
            // Create a bitmap that will hold the drawing
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.Clear(Color.White);

                    // Build a rounded‑rectangle path
                    using (var path = new GraphicsPath())
                    {
                        // Top‑left corner
                        path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
                        // Top edge
                        path.AddLine(radius, 0, width - radius, 0);
                        // Top‑right corner
                        path.AddArc(width - radius * 2, 0, radius * 2, radius * 2, 270, 90);
                        // Right edge
                        path.AddLine(width, radius, width, height - radius);
                        // Bottom‑right corner
                        path.AddArc(width - radius * 2, height - radius * 2, radius * 2, radius * 2, 0, 90);
                        // Bottom edge
                        path.AddLine(width - radius, height, radius, height);
                        // Bottom‑left corner
                        path.AddArc(0, height - radius * 2, radius * 2, radius * 2, 90, 90);
                        // Left edge
                        path.AddLine(0, height - radius, 0, radius);
                        path.CloseFigure();

                        // Fill the shape with a custom solid color
                        using (var brush = new SolidBrush(Color.FromArgb(255, 70, 130, 180))) // SteelBlue
                        {
                            graphics.FillPath(brush, path);
                        }

                        // Optional: draw a thin black outline
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and exit with error code
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
