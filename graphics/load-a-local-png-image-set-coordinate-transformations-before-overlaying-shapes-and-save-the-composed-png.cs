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
            // Prepare a writable folder next to the executable.
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            string inputPath = Path.Combine(outputDir, "input.png");
            string outputPath = Path.Combine(outputDir, "composed.png");

            // 1️⃣ Create a simple PNG that will serve as the source image.
            CreateSampleInputImage(inputPath);

            // 2️⃣ Load the PNG, apply transformations, overlay shapes, and save.
            ComposeImage(inputPath, outputPath);

            // Verify that the output file exists and report its size.
            if (File.Exists(outputPath))
            {
                var info = new FileInfo(outputPath);
                Console.WriteLine($"✅ Composed image saved to '{outputPath}' ({info.Length} bytes).");
            }
            else
            {
                Console.Error.WriteLine("❌ Failed to create the composed image.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine($"❗ Unexpected error: {ex.Message}");
            Console.Error.WriteLine(ex);
        }
    }

    /// <summary>
    /// Generates a 400×300 PNG with a light‑gray background and a few primitive drawings.
    /// </summary>
    static void CreateSampleInputImage(string path)
    {
        const int width = 400;
        const int height = 300;

        using (var bitmap = new Bitmap(width, height))
        {
            using (var g = Graphics.FromImage(bitmap))
            {
                // Background.
                g.Clear(Color.LightGray);

                // A light‑blue ellipse.
                using (var brush = new SolidBrush(Color.LightBlue))
                {
                    g.FillEllipse(brush, 50, 50, 100, 80);
                }

                // A diagonal reference line.
                using (var pen = new Pen(Color.DarkGray, 2))
                {
                    g.DrawLine(pen, 0, 0, width, height);
                }
            }

            // Save as PNG using the Aspose.Drawing‑exposed ImageFormat.
            bitmap.Save(path, ImageFormat.Png);
        }

        Console.WriteLine($"🖼️ Sample input image created at '{path}'.");
    }

    /// <summary>
    /// Loads the PNG, sets a world transform, draws additional graphics, and saves the result.
    /// </summary>
    static void ComposeImage(string inputPath, string outputPath)
    {
        // Load the existing PNG.
        using (var baseImage = (Bitmap)Image.FromFile(inputPath))
        {
            using (var g = Graphics.FromImage(baseImage))
            {
                // ----- Coordinate transformations -----
                // Translate, rotate 30°, then scale uniformly by 1.2.
                g.TranslateTransform(50f, 30f);
                g.RotateTransform(30f);
                g.ScaleTransform(1.2f, 1.2f);

                // ----- Overlay shapes -----

                // Semi‑transparent red rectangle.
                using (var redPen = new Pen(Color.Red, 3))
                {
                    g.DrawRectangle(redPen, new Rectangle(10, 10, 150, 100));
                }

                // Green diagonal line.
                using (var greenPen = new Pen(Color.Green, 2))
                {
                    g.DrawLine(greenPen, new Point(0, 0), new Point(200, 200));
                }

                // Blue ellipse with 50 % opacity.
                using (var blueBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                {
                    g.FillEllipse(blueBrush, new Rectangle(200, 50, 120, 80));
                }

                // Text label.
                using (var font = new Font("Arial", 16, FontStyle.Bold))
                using (var blackBrush = new SolidBrush(Color.Black))
                {
                    g.DrawString("Sample", font, blackBrush, new PointF(20, 150));
                }
            }

            // Save the composed image as PNG.
            baseImage.Save(outputPath, ImageFormat.Png);
        }

        Console.WriteLine($"🖌️ Composed image saved at '{outputPath}'.");
    }
}
