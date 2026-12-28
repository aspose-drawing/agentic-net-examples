using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names (relative to the current directory)
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "rotated_polygon.png");

        try
        {
            // -------------------------------------------------
            // 1. Create a simple input image programmatically.
            // -------------------------------------------------
            const int width = 200;
            const int height = 200;

            using (var bitmap = new Bitmap(width, height))
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                    // Draw a light gray border so we can see the original bounds
                    using (var borderPen = new Pen(Color.LightGray, 1))
                    {
                        g.DrawRectangle(borderPen, 0, 0, width - 1, height - 1);
                    }
                }

                // Save the bitmap as BMP (any format works for the load step)
                bitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // -------------------------------------------------
            // 2. Load the image, rotate the coordinate system,
            //    draw a polygon, and save as PNG.
            // -------------------------------------------------
            using (var image = Image.FromFile(inputPath))
            {
                // Ensure we are working with a bitmap that supports drawing
                using (var bitmap = new Bitmap(image))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // High quality rendering (optional but nice)
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;

                        // Move origin to the centre, rotate, then move back
                        graphics.TranslateTransform(width / 2f, height / 2f);
                        graphics.RotateTransform(30f); // 30 degrees
                        graphics.TranslateTransform(-width / 2f, -height / 2f);

                        // Define a triangle polygon (you can change points as needed)
                        PointF[] polygonPoints = new PointF[]
                        {
                            new PointF(50f, 150f),
                            new PointF(150f, 150f),
                            new PointF(100f, 50f)
                        };

                        // Draw the polygon with a blue pen
                        using (var pen = new Pen(Color.Blue, 2))
                        {
                            graphics.DrawPolygon(pen, polygonPoints);
                        }
                    }

                    // Save the result as PNG using Aspose.Drawing's ImageFormat.Png
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            // -------------------------------------------------
            // 3. Verify that the output file was created.
            // -------------------------------------------------
            if (File.Exists(outputPath))
            {
                Console.WriteLine($"Success! Output image saved to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Error: Output file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
