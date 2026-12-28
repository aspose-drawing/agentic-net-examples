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
            // Prepare file paths (relative to the current working directory)
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.png");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "diamond_clipped.png");

            // -----------------------------------------------------------------
            // Step 1: Create a sample input image if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(inputPath))
            {
                const int sampleWidth = 300;
                const int sampleHeight = 300;

                using (var sampleBitmap = new Bitmap(sampleWidth, sampleHeight))
                using (var g = Graphics.FromImage(sampleBitmap))
                {
                    // Fill background with a light gradient
                    using (var brush = new LinearGradientBrush(
                        new Point(0, 0),
                        new Point(sampleWidth, sampleHeight),
                        Color.LightBlue,
                        Color.LightGreen))
                    {
                        g.FillRectangle(brush, 0, 0, sampleWidth, sampleHeight);
                    }

                    // Draw a simple ellipse in the centre
                    using (var pen = new Pen(Color.DarkBlue, 4))
                    {
                        g.DrawEllipse(pen, 50, 50, sampleWidth - 100, sampleHeight - 100);
                    }

                    // Save the generated sample image
                    sampleBitmap.Save(inputPath, ImageFormat.Png);
                }

                Console.WriteLine($"Sample input image created at: {inputPath}");
            }

            // --------------------------------------------------------------
            // Step 2: Load the image, apply a diamond clipping region, fill it
            // --------------------------------------------------------------
            using (var bitmap = new Bitmap(inputPath))
            {
                int width = bitmap.Width;
                int height = bitmap.Height;

                // Define the diamond shape (a rotated square)
                Point[] diamondPoints = new Point[]
                {
                    new Point(width / 2, 0),          // Top middle
                    new Point(width, height / 2),     // Right middle
                    new Point(width / 2, height),    // Bottom middle
                    new Point(0, height / 2)          // Left middle
                };

                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(diamondPoints);

                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // Clip drawing to the diamond shape
                        graphics.SetClip(path, CombineMode.Replace);

                        // Fill the clipped area with a semi‑transparent red brush
                        using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                        {
                            graphics.FillPath(brush, path);
                        }
                    }
                }

                // --------------------------------------------------------------
                // Step 3: Save the result as PNG
                // --------------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Diamond‑clipped image saved at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow them silently
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
