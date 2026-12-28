using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        const int starPoints = 5;
        const float outerRadius = 150f;
        const float innerRadius = 60f;
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "star.png");

        try
        {
            // Create a bitmap and obtain a graphics object.
            using (var bitmap = new Bitmap(width, height))
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Optional: improve rendering quality.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);

                // Compute star vertices.
                PointF[] points = new PointF[starPoints * 2];
                float angleStep = 360f / (starPoints * 2);
                float angle = -90f; // start at the top

                for (int i = 0; i < points.Length; i++)
                {
                    float radius = (i % 2 == 0) ? outerRadius : innerRadius;
                    float rad = (float)(Math.PI * angle / 180.0);
                    float x = width / 2f + radius * (float)Math.Cos(rad);
                    float y = height / 2f + radius * (float)Math.Sin(rad);
                    points[i] = new PointF(x, y);
                    angle += angleStep;
                }

                // Close the star shape by adding the first point at the end.
                PointF[] closedPoints = new PointF[points.Length + 1];
                Array.Copy(points, closedPoints, points.Length);
                closedPoints[closedPoints.Length - 1] = points[0];

                // Draw the star using a pen.
                using (var pen = new Pen(Color.Gold, 3))
                {
                    graphics.DrawLines(pen, closedPoints);
                }

                // Save the bitmap as PNG.
                bitmap.Save(outputFile, ImageFormat.Png);
            }

            // Verify that the file was created successfully.
            if (File.Exists(outputFile))
            {
                FileInfo info = new FileInfo(outputFile);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Star image successfully saved to: {outputFile}");
                    Console.WriteLine($"File size: {info.Length} bytes");
                }
                else
                {
                    Console.Error.WriteLine("Error: The output file was created but is empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Error: The output file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions; report them.
            Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
