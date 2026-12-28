using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare output folder
        string outputFolder = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputFolder);

        // Create a simple background image programmatically
        const int width = 400;
        const int height = 400;
        string backgroundPath = Path.Combine(outputFolder, "background.png");
        using (var backgroundBmp = new Bitmap(width, height))
        {
            using (var g = Graphics.FromImage(backgroundBmp))
            {
                g.Clear(Color.LightGray);
                // Optional: draw a border to visualize the original image
                using (var pen = new Pen(Color.DarkGray, 2))
                {
                    g.DrawRectangle(pen, 1, 1, width - 2, height - 2);
                }
            }
            backgroundBmp.Save(backgroundPath, ImageFormat.Png);
        }

        // Load the background image
        using (var background = new Bitmap(backgroundPath))
        {
            // Create a graphics object for drawing
            using (var graphics = Graphics.FromImage(background))
            {
                // Build a heart shape using Bezier curves
                var heartPath = new GraphicsPath();
                float w = background.Width;
                float h = background.Height;
                float cx = w / 2f;
                float cy = h / 2f;
                float size = Math.Min(w, h) * 0.4f; // overall size of the heart
                float top = cy - size / 2f;
                float bottom = cy + size / 2f;

                // Left half of the heart
                heartPath.StartFigure();
                heartPath.AddBezier(
                    cx, top,
                    cx - size, top - size,
                    cx - size * 1.5f, cy,
                    cx, bottom);
                // Right half of the heart
                heartPath.AddBezier(
                    cx, bottom,
                    cx + size * 1.5f, cy,
                    cx + size, top - size,
                    cx, top);
                heartPath.CloseFigure();

                // Clip drawing to the heart shape
                graphics.SetClip(heartPath, CombineMode.Replace);

                // Fill the heart with a solid color
                using (var brush = new SolidBrush(Color.Red))
                {
                    graphics.FillPath(brush, heartPath);
                }

                // Optional: draw the heart outline
                using (var outlinePen = new Pen(Color.Black, 2))
                {
                    graphics.DrawPath(outlinePen, heartPath);
                }
            }

            // Save the result as PNG
            string resultPath = Path.Combine(outputFolder, "heart_clipped.png");
            background.Save(resultPath, ImageFormat.Png);
            Console.WriteLine($"Image saved to: {resultPath}");
        }
    }
}
