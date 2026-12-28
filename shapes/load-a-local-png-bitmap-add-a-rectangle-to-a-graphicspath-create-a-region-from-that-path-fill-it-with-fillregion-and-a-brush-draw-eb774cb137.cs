using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file paths relative to the current directory
        string inputPath = Path.Combine(Environment.CurrentDirectory, "input.png");
        string outputPath = Path.Combine(Environment.CurrentDirectory, "output.png");

        // Step 1: Create a sample PNG bitmap to work with
        CreateSampleInputImage(inputPath);

        // Step 2: Load the PNG, add a rectangle via GraphicsPath, create a Region,
        // fill the region, draw its outline, and save the result.
        ProcessImage(inputPath, outputPath);

        Console.WriteLine($"Processing completed successfully. Output saved to: {outputPath}");
    }

    private static void CreateSampleInputImage(string path)
    {
        // Create a 200x200 pixel bitmap with a light gray background
        using (var bitmap = new Bitmap(200, 200, PixelFormat.Format32bppArgb))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.LightGray);

            // Draw a simple ellipse to make the input non‑empty
            using (var pen = new Pen(Color.DarkGray, 2))
            {
                graphics.DrawEllipse(pen, new Rectangle(20, 20, 160, 160));
            }

            // Save as PNG
            bitmap.Save(path, ImageFormat.Png);
        }

        Console.WriteLine($"Sample input image created at: {path}");
    }

    private static void ProcessImage(string inputPath, string outputPath)
    {
        // Load the bitmap from the file
        using (var bitmap = (Bitmap)Image.FromFile(inputPath))
        using (var graphics = Graphics.FromImage(bitmap))
        {
            // Create a GraphicsPath and add a rectangle to it
            using (var path = new GraphicsPath())
            {
                Rectangle rect = new Rectangle(50, 50, 100, 100);
                path.AddRectangle(rect);

                // Create a Region from the path
                using (var region = new Region(path))
                {
                    // Fill the region with a semi‑transparent blue brush
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                    {
                        graphics.FillRegion(brush, region);
                    }

                    // Draw the outline of the rectangle with a red pen
                    using (var pen = new Pen(Color.Red, 3))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
            }

            // Save the modified bitmap as PNG
            bitmap.Save(outputPath, ImageFormat.Png);
        }
    }
}
