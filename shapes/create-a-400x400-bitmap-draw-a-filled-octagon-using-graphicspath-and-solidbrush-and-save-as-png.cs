using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 400;
        const int radius = 150;
        const int centerX = width / 2;
        const int centerY = height / 2;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "octagon.png");

        try
        {
            // Create bitmap and graphics surface
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);

                // Calculate octagon vertices
                Point[] octagonPoints = new Point[8];
                for (int i = 0; i < 8; i++)
                {
                    double angle = i * Math.PI / 4; // 45° steps
                    int x = centerX + (int)(radius * Math.Cos(angle));
                    int y = centerY + (int)(radius * Math.Sin(angle));
                    octagonPoints[i] = new Point(x, y);
                }

                // Build path and draw filled octagon with outline
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(octagonPoints);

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
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify file creation
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Octagon image successfully saved to: {outputPath}");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to save the octagon image: file does not exist after saving.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }
}
