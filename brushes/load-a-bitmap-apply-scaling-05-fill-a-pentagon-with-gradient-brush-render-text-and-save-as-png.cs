using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        try
        {
            // Prepare a temporary working folder
            string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
            Directory.CreateDirectory(workFolder);

            // Paths for the source and result images
            string sourcePath = Path.Combine(workFolder, "source.png");
            string resultPath = Path.Combine(workFolder, "result.png");

            // -----------------------------------------------------------------
            // 1. Create a simple source bitmap and save it locally
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightBlue);
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    using (var pen = new Pen(Color.DarkBlue, 3))
                    {
                        g.DrawEllipse(pen, 20, 20, 160, 160);
                    }
                }

                sourceBitmap.Save(sourcePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // 2. Load the bitmap, scale it to 50%, draw a pentagon with a gradient,
            //    render some text, and save the final image as PNG.
            // -----------------------------------------------------------------
            using (var original = new Bitmap(sourcePath))
            {
                int newWidth = (int)(original.Width * 0.5);
                int newHeight = (int)(original.Height * 0.5);

                using (var resultBitmap = new Bitmap(newWidth, newHeight))
                {
                    using (var g = Graphics.FromImage(resultBitmap))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                        // Scale the original image into the new bitmap
                        g.DrawImage(original, new Rectangle(0, 0, newWidth, newHeight));

                        // -----------------------------------------------------------------
                        // 3. Define a pentagon centered in the image
                        // -----------------------------------------------------------------
                        PointF[] pentagon = CreatePentagonPoints(
                            centerX: newWidth / 2f,
                            centerY: newHeight / 2f,
                            radius: Math.Min(newWidth, newHeight) / 3f);

                        using (var path = new GraphicsPath())
                        {
                            path.AddPolygon(pentagon);

                            // Gradient brush for the pentagon
                            using (var gradientBrush = new LinearGradientBrush(
                                new RectangleF(0, 0, newWidth, newHeight),
                                Color.Yellow,
                                Color.Orange,
                                LinearGradientMode.ForwardDiagonal))
                            {
                                g.FillPath(gradientBrush, path);
                            }

                            // Optional outline for the pentagon
                            using (var outlinePen = new Pen(Color.DarkOrange, 2))
                            {
                                g.DrawPath(outlinePen, path);
                            }
                        }

                        // -----------------------------------------------------------------
                        // 4. Render text over the image
                        // -----------------------------------------------------------------
                        string text = "Aspose.Drawing Demo";
                        using (var font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold, GraphicsUnit.Point))
                        using (var textBrush = new SolidBrush(Color.Black))
                        {
                            // Measure text to position it near the bottom‑right corner
                            SizeF textSize = g.MeasureString(text, font);
                            PointF textPos = new PointF(
                                newWidth - textSize.Width - 10,
                                newHeight - textSize.Height - 10);

                            g.DrawString(text, font, textBrush, textPos);
                        }
                    }

                    // Save the final image as PNG
                    resultBitmap.Save(resultPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Processing completed successfully. Result saved to: {resultPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    /// <summary>
    /// Generates the five points of a regular pentagon.
    /// </summary>
    private static PointF[] CreatePentagonPoints(float centerX, float centerY, float radius)
    {
        PointF[] points = new PointF[5];
        // Pentagram angle offset so that one point is upwards
        const float startAngle = -MathF.PI / 2;
        const float step = 2 * MathF.PI / 5;

        for (int i = 0; i < 5; i++)
        {
            float angle = startAngle + i * step;
            points[i] = new PointF(
                centerX + radius * MathF.Cos(angle),
                centerY + radius * MathF.Sin(angle));
        }

        return points;
    }
}
