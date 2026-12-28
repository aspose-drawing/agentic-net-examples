using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            const int width = 400;
            const int height = 400;
            const int radius = 150;
            float centerX = width / 2f;
            float centerY = height / 2f;

            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill background
                graphics.Clear(Color.White);

                // Calculate hexagon vertices
                var points = new PointF[6];
                for (int i = 0; i < 6; i++)
                {
                    double angle = Math.PI / 3.0 * i - Math.PI / 2.0; // start at top
                    points[i] = new PointF(
                        centerX + radius * (float)Math.Cos(angle),
                        centerY + radius * (float)Math.Sin(angle));
                }

                // Build path and draw
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(points);

                    using (var brush = new SolidBrush(Color.CornflowerBlue))
                    {
                        graphics.FillPath(brush, path);
                    }

                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }

                // Save as PNG
                const string outputFile = "hexagon.png";
                bitmap.Save(outputFile, ImageFormat.Png);
                Console.WriteLine($"Hexagon image saved to '{outputFile}'.");
            }

            // Verify the output file
            var fileInfo = new FileInfo("hexagon.png");
            if (!fileInfo.Exists)
                throw new InvalidOperationException("Failed to create the output file.");
            if (fileInfo.Length == 0)
                throw new InvalidOperationException("Output file is empty.");

            Console.WriteLine($"File verification passed: size = {fileInfo.Length} bytes.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }
}
