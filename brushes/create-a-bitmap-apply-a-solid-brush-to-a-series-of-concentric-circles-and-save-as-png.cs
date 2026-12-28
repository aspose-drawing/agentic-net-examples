using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const int width = 400;
        const int height = 400;
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "concentric_circles.png");

        try
        {
            // Create a blank bitmap
            using (var bitmap = new Bitmap(width, height))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Fill background
                    graphics.Clear(Color.White);

                    // Define colors for the concentric circles
                    Color[] colors = new[]
                    {
                        Color.Red,
                        Color.Orange,
                        Color.Yellow,
                        Color.Green,
                        Color.Blue,
                        Color.Indigo,
                        Color.Violet
                    };

                    int maxRadius = Math.Min(width, height) / 2 - 10;
                    int step = maxRadius / colors.Length;

                    // Draw circles from outermost to innermost
                    for (int i = 0; i < colors.Length; i++)
                    {
                        int radius = maxRadius - i * step;
                        if (radius <= 0) break;

                        using (var brush = new SolidBrush(colors[i]))
                        {
                            float x = (width / 2f) - radius;
                            float y = (height / 2f) - radius;
                            float diameter = radius * 2f;
                            graphics.FillEllipse(brush, x, y, diameter, diameter);
                        }
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and is non‑empty
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"Image saved successfully: {outputPath} ({info.Length} bytes)");
                }
                else
                {
                    Console.Error.WriteLine($"Image file exists but is empty: {outputPath}");
                }
            }
            else
            {
                Console.Error.WriteLine($"Failed to create image file: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }
}
