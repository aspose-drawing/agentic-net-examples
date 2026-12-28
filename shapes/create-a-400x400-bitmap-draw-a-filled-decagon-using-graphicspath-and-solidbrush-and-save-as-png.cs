using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        const int width = 400;
        const int height = 400;
        const int sides = 10;               // Decagon
        const float radius = 150f;           // Radius of the decagon
        const float centerX = width / 2f;
        const float centerY = height / 2f;

        string outputPath = Path.Combine(Environment.CurrentDirectory, "decagon.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Enable anti-aliasing for smoother edges
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Compute the vertices of the decagon
                    PointF[] points = new PointF[sides];
                    for (int i = 0; i < sides; i++)
                    {
                        double angle = 2 * Math.PI * i / sides - Math.PI / 2; // start at top
                        float x = centerX + radius * (float)Math.Cos(angle);
                        float y = centerY + radius * (float)Math.Sin(angle);
                        points[i] = new PointF(x, y);
                    }

                    // Build a GraphicsPath containing the decagon polygon
                    using (var path = new GraphicsPath())
                    {
                        path.AddPolygon(points);

                        // Fill the decagon with a solid brush
                        using (var brush = new SolidBrush(Color.CornflowerBlue))
                        {
                            graphics.FillPath(brush, path);
                        }

                        // Optional: draw the outline
                        using (var pen = new Pen(Color.Black, 2))
                        {
                            graphics.DrawPath(pen, path);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Decagon image successfully saved to: {outputPath}");
                return 0;
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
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
