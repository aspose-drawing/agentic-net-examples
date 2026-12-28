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
            // -----------------------------------------------------------------
            // 1. Create a simple background image (800x600) and save it locally.
            // -----------------------------------------------------------------
            const int width = 800;
            const int height = 600;
            const string backgroundPath = "background.png";

            using (var backgroundBitmap = new Bitmap(width, height))
            using (var bgGraphics = Graphics.FromImage(backgroundBitmap))
            {
                // Fill the background with a light gray color.
                using (var backBrush = new SolidBrush(Color.LightGray))
                {
                    bgGraphics.FillRectangle(backBrush, 0, 0, width, height);
                }

                // Optionally draw a subtle grid to make the background more interesting.
                using (var gridPen = new Pen(Color.FromArgb(50, Color.DarkGray), 1))
                {
                    const int step = 50;
                    for (int x = 0; x <= width; x += step)
                        bgGraphics.DrawLine(gridPen, x, 0, x, height);
                    for (int y = 0; y <= height; y += step)
                        bgGraphics.DrawLine(gridPen, 0, y, width, y);
                }

                // Save the background image as PNG.
                backgroundBitmap.Save(backgroundPath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // 2. Load the background image and start composing the final picture.
            // -----------------------------------------------------------------
            using (var baseImage = Image.FromFile(backgroundPath))
            using (var graphics = Graphics.FromImage(baseImage))
            {
                // Enable high-quality rendering.
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // -----------------------------------------------------------------
                // 3. Overlay shapes.
                // -----------------------------------------------------------------
                // Red rectangle with a thick pen.
                using (var rectPen = new Pen(Color.Red, 4))
                {
                    var rect = new Rectangle(100, 100, 300, 200);
                    graphics.DrawRectangle(rectPen, rect);
                }

                // Semi‑transparent blue ellipse.
                using (var ellipseBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                {
                    var ellipseRect = new Rectangle(250, 250, 300, 200);
                    graphics.FillEllipse(ellipseBrush, ellipseRect);
                }

                // -----------------------------------------------------------------
                // 4. Render multi‑line text with varying font sizes.
                // -----------------------------------------------------------------
                string[] lines = { "Aspose.Drawing Demo", "Multi‑line Text", "Large Title" };
                float[] fontSizes = { 24f, 18f, 36f };
                Color[] colors = { Color.Black, Color.DarkGreen, Color.Maroon };
                PointF startPoint = new PointF(120f, 120f);
                const float lineSpacing = 1.2f; // multiplier for line height

                for (int i = 0; i < lines.Length; i++)
                {
                    using (var font = new Font("Arial", fontSizes[i], FontStyle.Bold, GraphicsUnit.Point))
                    using (var brush = new SolidBrush(colors[i]))
                    {
                        // Measure the height of the current line to calculate Y offset.
                        var sizeF = graphics.MeasureString(lines[i], font);
                        graphics.DrawString(lines[i], font, brush, startPoint);
                        startPoint.Y += sizeF.Height * lineSpacing;
                    }
                }

                // -----------------------------------------------------------------
                // 5. Save the final composition as PNG.
                // -----------------------------------------------------------------
                const string outputPath = "output.png";
                baseImage.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Composition saved successfully to '{Path.GetFullPath(outputPath)}'.");
            }

            // Clean up the temporary background file (optional).
            if (File.Exists(backgroundPath))
            {
                File.Delete(backgroundPath);
            }
        }
        catch (Exception ex)
        {
            // Report any error; do not swallow it silently.
            Console.Error.WriteLine("An error occurred while creating the image composition:");
            Console.Error.WriteLine(ex);
        }
    }
}
