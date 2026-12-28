using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output folder (relative to the current directory)
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // -----------------------------------------------------------------
            // 1. Create sample input images (red circle and blue rectangle)
            // -----------------------------------------------------------------
            string redCirclePath = Path.Combine(outputDir, "red_circle.png");
            CreateRedCircleImage(redCirclePath, 200, 200);

            string blueRectPath = Path.Combine(outputDir, "blue_rect.png");
            CreateBlueRectangleImage(blueRectPath, 200, 200);

            // -----------------------------------------------------------------
            // 2. Combine the created images into a single scene
            // -----------------------------------------------------------------
            string combinedPath = Path.Combine(outputDir, "combined.png");
            CombineImages(redCirclePath, blueRectPath, combinedPath);

            Console.WriteLine($"Combined image saved successfully to: {combinedPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly
            Console.Error.WriteLine("An error occurred while creating or combining images:");
            Console.Error.WriteLine(ex);
        }
    }

    private static void CreateRedCircleImage(string filePath, int width, int height)
    {
        using (var bitmap = new Bitmap(width, height))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (var brush = new SolidBrush(Color.Red))
                {
                    // Draw a centered circle
                    int margin = 25;
                    graphics.FillEllipse(brush, margin, margin, width - 2 * margin, height - 2 * margin);
                }
            }

            // Save as PNG using the Aspose.Drawing ImageFormat
            bitmap.Save(filePath, ImageFormat.Png);
        }
    }

    private static void CreateBlueRectangleImage(string filePath, int width, int height)
    {
        using (var bitmap = new Bitmap(width, height))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (var brush = new SolidBrush(Color.Blue))
                {
                    // Draw a rectangle that touches the edges
                    int margin = 20;
                    graphics.FillRectangle(brush, margin, margin, width - 2 * margin, height - 2 * margin);
                }
            }

            bitmap.Save(filePath, ImageFormat.Png);
        }
    }

    private static void CombineImages(string redCirclePath, string blueRectPath, string outputPath)
    {
        const int finalWidth = 400;
        const int finalHeight = 300;

        using (var finalBitmap = new Bitmap(finalWidth, finalHeight))
        {
            using (var graphics = Graphics.FromImage(finalBitmap))
            {
                // Background
                graphics.Clear(Color.LightGray);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                // Load and draw the red circle on the left side
                using (var redBmp = new Bitmap(redCirclePath))
                {
                    graphics.DrawImage(redBmp, new Rectangle(0, 0, 200, 200));
                }

                // Load and draw the blue rectangle on the right side, slightly lower
                using (var blueBmp = new Bitmap(blueRectPath))
                {
                    graphics.DrawImage(blueBmp, new Rectangle(200, 100, 200, 200));
                }

                // Add an extra drawing element: a green diagonal line across the whole canvas
                using (var pen = new Pen(Color.Green, 5))
                {
                    graphics.DrawLine(pen, 0, finalHeight - 1, finalWidth, 0);
                }

                // Add some text using a built‑in font
                using (var textBrush = new SolidBrush(Color.Black))
                {
                    var font = new Font(FontFamily.GenericSansSerif, 16, FontStyle.Bold);
                    var format = new StringFormat { Alignment = StringAlignment.Center };
                    graphics.DrawString("Combined Scene", font, textBrush,
                        new RectangleF(0, finalHeight - 40, finalWidth, 30), format);
                }
            }

            // Save the combined image as PNG
            finalBitmap.Save(outputPath, ImageFormat.Png);
        }
    }
}
