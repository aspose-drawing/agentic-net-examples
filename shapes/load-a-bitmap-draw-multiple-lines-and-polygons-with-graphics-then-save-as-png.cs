using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a simple input bitmap file in the current directory.
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_input.bmp");
            CreateSampleInputIfMissing(inputPath);

            // Load the bitmap.
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                // Obtain a Graphics object for drawing.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering.
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                    // Draw a red rectangle using four lines.
                    using (Pen penRed = new Pen(Color.Red, 2))
                    {
                        graphics.DrawLine(penRed, 10, 10, bitmap.Width - 10, 10);
                        graphics.DrawLine(penRed, bitmap.Width - 10, 10, bitmap.Width - 10, bitmap.Height - 10);
                        graphics.DrawLine(penRed, bitmap.Width - 10, bitmap.Height - 10, 10, bitmap.Height - 10);
                        graphics.DrawLine(penRed, 10, bitmap.Height - 10, 10, 10);
                    }

                    // Draw a blue triangle.
                    using (Pen penBlue = new Pen(Color.Blue, 3))
                    {
                        Point[] triangle = {
                            new Point(bitmap.Width / 2, 30),
                            new Point(bitmap.Width - 30, bitmap.Height - 30),
                            new Point(30, bitmap.Height - 30)
                        };
                        graphics.DrawPolygon(penBlue, triangle);
                    }

                    // Fill a semi‑transparent green pentagon.
                    using (SolidBrush brushGreen = new SolidBrush(Color.FromArgb(128, Color.Green)))
                    {
                        Point[] pentagon = {
                            new Point(bitmap.Width / 2, 60),
                            new Point(bitmap.Width / 2 + 30, 90),
                            new Point(bitmap.Width / 2 + 15, 130),
                            new Point(bitmap.Width / 2 - 15, 130),
                            new Point(bitmap.Width / 2 - 30, 90)
                        };
                        graphics.FillPolygon(brushGreen, pentagon);
                    }
                }

                // Save the modified bitmap as PNG.
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Propagate the error with a clear message.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }

    /// <summary>
    /// Creates a simple 200×200 light‑gray bitmap if the file does not already exist.
    /// </summary>
    private static void CreateSampleInputIfMissing(string path)
    {
        if (File.Exists(path))
            return;

        using (Bitmap bmp = new Bitmap(200, 200))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
            }
            bmp.Save(path, ImageFormat.Bmp);
            Console.WriteLine($"Created sample input bitmap at: {path}");
        }
    }
}
