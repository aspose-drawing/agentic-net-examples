using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define a simple set of lines (start and end points)
        var lines = new List<(PointF Start, PointF End)>
        {
            (new PointF(50, 50), new PointF(150, 50)),
            (new PointF(150, 50), new PointF(150, 150)),
            (new PointF(150, 150), new PointF(50, 150)),
            (new PointF(50, 150), new PointF(50, 50)),
            (new PointF(50, 50), new PointF(150, 150)), // diagonal
            (new PointF(150, 50), new PointF(50, 150))  // other diagonal
        };

        // Scaling factor (e.g., 2.0 means double size)
        const float scaleX = 2.0f;
        const float scaleY = 2.0f;

        // Output image dimensions (original size * scaling factor)
        int width = (int)(200 * scaleX);
        int height = (int)(200 * scaleY);
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "scaled_lines.png");

        // Create bitmap and draw
        using (var bitmap = new Bitmap(width, height))
        using (var graphics = Graphics.FromImage(bitmap))
        using (var pen = new Pen(Color.Black, 2))
        {
            // Clear background
            graphics.Clear(Color.White);

            // Apply scaling transformation
            graphics.ScaleTransform(scaleX, scaleY);

            // Draw each line
            foreach (var line in lines)
            {
                graphics.DrawLine(pen, line.Start, line.End);
            }

            // Save as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"Image saved successfully to: {outputPath}");
    }
}
