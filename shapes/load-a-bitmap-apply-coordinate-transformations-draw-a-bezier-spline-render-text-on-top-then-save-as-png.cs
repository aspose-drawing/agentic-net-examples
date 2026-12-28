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
            // Determine working directory and file paths
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string inputPath = Path.Combine(baseDir, "input.png");
            string outputPath = Path.Combine(baseDir, "output.png");

            // Create a simple source bitmap if it does not already exist
            CreateSampleInputBitmap(inputPath);

            // Load the bitmap
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                // Obtain a Graphics object for drawing
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // High‑quality rendering settings
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    // Apply coordinate transformations
                    g.TranslateTransform(50f, 50f);
                    g.RotateTransform(30f);
                    g.ScaleTransform(1.2f, 1.2f);

                    // Draw a Bezier spline using a blue pen
                    using (Pen bezierPen = Pens.Blue)
                    {
                        PointF p1 = new PointF(0, 0);
                        PointF p2 = new PointF(100, -50);
                        PointF p3 = new PointF(200, 150);
                        PointF p4 = new PointF(300, 0);
                        g.DrawBezier(bezierPen, p1, p2, p3, p4);
                    }

                    // Reset transformation before drawing text (optional)
                    g.ResetTransform();

                    // Render text on top using a blue brush
                    using (Brush textBrush = Brushes.Blue)
                    using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                    {
                        const string text = "Aspose.Drawing Demo";
                        SizeF textSize = g.MeasureString(text, font);
                        PointF textPos = new PointF(
                            (bitmap.Width - textSize.Width) / 2,
                            (bitmap.Height - textSize.Height) / 2);
                        g.DrawString(text, font, textBrush, textPos);
                    }
                }

                // Save the modified image as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }

    // Helper method to generate a simple input bitmap
    private static void CreateSampleInputBitmap(string path)
    {
        using (Bitmap bmp = new Bitmap(400, 300))
        using (Graphics g = Graphics.FromImage(bmp))
        using (Brush background = new SolidBrush(Color.LightGray))
        {
            g.FillRectangle(background, 0, 0, bmp.Width, bmp.Height);
            using (Pen border = new Pen(Color.DarkGray, 2))
            {
                g.DrawRectangle(border, 0, 0, bmp.Width - 1, bmp.Height - 1);
            }
            bmp.Save(path, ImageFormat.Png);
        }
    }
}
