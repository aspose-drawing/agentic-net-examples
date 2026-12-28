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
        // Define file names relative to the current directory
        string inputFile = Path.Combine(Environment.CurrentDirectory, "input.bmp");
        string outputFile = Path.Combine(Environment.CurrentDirectory, "output.png");

        try
        {
            // Step 1: Create a simple bitmap and save it as BMP (the source image)
            CreateSampleBitmap(inputFile);

            // Step 2: Load the bitmap, draw a closed curve, and save as PNG
            using (Bitmap bitmap = new Bitmap(inputFile))
            {
                // Ensure the bitmap is in a pixel format that supports drawing
                if (bitmap.PixelFormat != PixelFormat.Format32bppArgb &&
                    bitmap.PixelFormat != PixelFormat.Format24bppRgb)
                {
                    // Convert to a known format if necessary
                    using (Bitmap clone = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics g = Graphics.FromImage(clone))
                        {
                            g.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
                        }
                        DrawClosedCurveAndSave(clone, outputFile);
                    }
                }
                else
                {
                    DrawClosedCurveAndSave(bitmap, outputFile);
                }
            }

            Console.WriteLine($"Closed curve drawn and saved to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex);
            Environment.Exit(1);
        }
    }

    // Creates a plain white bitmap with a small red rectangle for visual reference
    private static void CreateSampleBitmap(string path)
    {
        const int width = 200;
        const int height = 200;

        using (Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                using (Brush brush = new SolidBrush(Color.LightCoral))
                {
                    g.FillRectangle(brush, 50, 50, 100, 100);
                }
            }

            // Ensure the directory exists
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            bmp.Save(path, ImageFormat.Bmp);
        }
    }

    // Draws a closed curve on the provided bitmap and saves it as PNG
    private static void DrawClosedCurveAndSave(Bitmap bitmap, string outputPath)
    {
        // Define points for the closed curve (a simple star shape)
        PointF[] points = new PointF[]
        {
            new PointF(100, 20),
            new PointF(120, 80),
            new PointF(180, 80),
            new PointF(130, 120),
            new PointF(150, 180),
            new PointF(100, 140),
            new PointF(50, 180),
            new PointF(70, 120),
            new PointF(20, 80),
            new PointF(80, 80)
        };

        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            // Optional: improve rendering quality
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (Pen pen = new Pen(Color.Blue, 3))
            {
                graphics.DrawClosedCurve(pen, points);
            }
        }

        // Save the modified bitmap as PNG
        bitmap.Save(outputPath, ImageFormat.Png);
    }
}
