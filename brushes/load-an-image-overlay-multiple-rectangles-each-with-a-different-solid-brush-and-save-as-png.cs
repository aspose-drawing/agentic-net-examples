using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names relative to the current directory
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_output.png");

        try
        {
            // -----------------------------------------------------------------
            // 1. Create a simple source image if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(inputPath))
            {
                CreateSampleInput(inputPath);
                Console.WriteLine($"Created sample input image at: {inputPath}");
            }

            // -----------------------------------------------------------------
            // 2. Load the image, draw rectangles with different brushes, save.
            // -----------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Define a set of rectangles and their corresponding semi‑transparent brushes
                    var overlays = new[]
                    {
                        new { Rect = new Rectangle(10, 10, 80, 60), Brush = new SolidBrush(Color.FromArgb(128, Color.Red)) },
                        new { Rect = new Rectangle(50, 40, 100, 80), Brush = new SolidBrush(Color.FromArgb(128, Color.Green)) },
                        new { Rect = new Rectangle(120, 20, 60, 100), Brush = new SolidBrush(Color.FromArgb(128, Color.Blue)) }
                    };

                    // Draw each rectangle. Each brush is disposed after use.
                    foreach (var item in overlays)
                    {
                        using (item.Brush)
                        {
                            graphics.FillRectangle(item.Brush, item.Rect);
                        }
                    }
                }

                // Save the modified image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            Console.WriteLine($"Overlay image saved as PNG to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow – report and rethrow so the caller sees the failure.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Creates a small bitmap with a light‑gray background and a simple ellipse.
    /// The image is saved as PNG to the supplied path.
    /// </summary>
    static void CreateSampleInput(string path)
    {
        const int width = 200;
        const int height = 150;

        using (Bitmap bmp = new Bitmap(width, height))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // Fill background
                g.Clear(Color.LightGray);

                // Draw a thin ellipse for visual interest
                using (Pen pen = new Pen(Color.DarkGray, 2))
                {
                    g.DrawEllipse(pen, 20, 20, width - 40, height - 40);
                }
            }

            // Save the generated bitmap as PNG
            bmp.Save(path, ImageFormat.Png);
        }
    }
}
