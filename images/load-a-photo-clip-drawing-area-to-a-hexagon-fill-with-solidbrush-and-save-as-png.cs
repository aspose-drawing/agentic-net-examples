using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file paths (relative to the current directory)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.jpg");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "hexagon_clipped.png");

        // -----------------------------------------------------------------
        // Step 1: Create a sample input image if it does not already exist.
        // -----------------------------------------------------------------
        if (!File.Exists(inputPath))
        {
            using (var bmp = new Bitmap(400, 300))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    // Background
                    g.Clear(Color.LightBlue);

                    // Draw a simple shape to make the image recognizable
                    using (var pen = new Pen(Color.Red, 5))
                    {
                        g.DrawEllipse(pen, 50, 50, 300, 200);
                    }
                }

                // Save as JPEG (the format is not critical for the demo)
                bmp.Save(inputPath, ImageFormat.Jpeg);
            }

            Console.WriteLine($"Sample input image created at: {inputPath}");
        }

        // --------------------------------------------------------------
        // Step 2: Load the photo, apply a hexagonal clipping region,
        // fill the clipped area with a solid brush, and save as PNG.
        // --------------------------------------------------------------
        using (var original = new Bitmap(inputPath))
        {
            // Create a new bitmap to hold the result (same dimensions)
            using (var result = new Bitmap(original.Width, original.Height))
            {
                using (var graphics = Graphics.FromImage(result))
                {
                    // Draw the original photo onto the result bitmap
                    graphics.DrawImage(original, 0, 0, original.Width, original.Height);

                    // Calculate hexagon vertices (centered, size based on image)
                    float width = original.Width;
                    float height = original.Height;
                    float radius = Math.Min(width, height) * 0.4f; // 40% of the smaller dimension
                    float centerX = width / 2f;
                    float centerY = height / 2f;

                    PointF[] hexPoints = new PointF[6];
                    for (int i = 0; i < 6; i++)
                    {
                        // Start at the top point and go clockwise
                        double angle = Math.PI / 3 * i - Math.PI / 2;
                        hexPoints[i] = new PointF(
                            centerX + radius * (float)Math.Cos(angle),
                            centerY + radius * (float)Math.Sin(angle));
                    }

                    // Create the clipping path (hexagon)
                    using (var clipPath = new GraphicsPath())
                    {
                        clipPath.AddPolygon(hexPoints);
                        graphics.SetClip(clipPath);

                        // Fill the clipped region with a semi‑transparent solid brush
                        using (var brush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                        {
                            graphics.FillRectangle(brush, 0, 0, original.Width, original.Height);
                        }
                    }

                    // Save the final image as PNG
                    result.Save(outputPath, ImageFormat.Png);
                }
            }
        }

        Console.WriteLine($"Hexagon‑clipped image saved at: {outputPath}");
    }
}
