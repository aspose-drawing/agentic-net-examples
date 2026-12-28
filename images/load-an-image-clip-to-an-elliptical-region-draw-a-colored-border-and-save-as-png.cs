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
            // Work in the application directory – no absolute paths.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string sourcePath = Path.Combine(baseDir, "source.png");
            string outputPath = Path.Combine(baseDir, "clipped.png");

            // 1️⃣ Create a sample source image that we will later load.
            CreateSampleSourceImage(sourcePath, 300, 200);

            // 2️⃣ Load the image from disk.
            using (Bitmap sourceBitmap = new Bitmap(sourcePath))
            {
                // 3️⃣ Prepare a destination bitmap with the same dimensions.
                using (Bitmap destBitmap = new Bitmap(
                    sourceBitmap.Width,
                    sourceBitmap.Height,
                    PixelFormat.Format32bppPArgb))
                {
                    using (Graphics g = Graphics.FromImage(destBitmap))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;

                        // Define an elliptical clipping region that covers the whole image.
                        Rectangle ellipseRect = new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height);
                        using (GraphicsPath clipPath = new GraphicsPath())
                        {
                            clipPath.AddEllipse(ellipseRect);
                            g.SetClip(clipPath, CombineMode.Replace);

                            // Draw the source image – only the ellipse area will be rendered.
                            g.DrawImage(sourceBitmap, 0, 0, sourceBitmap.Width, sourceBitmap.Height);
                        }

                        // Remove the clip so we can draw the border around the ellipse.
                        g.ResetClip();

                        // 4️⃣ Draw a colored border around the ellipse.
                        using (Pen borderPen = new Pen(Color.Crimson, 5))
                        {
                            g.DrawEllipse(borderPen, ellipseRect);
                        }
                    }

                    // 5️⃣ Save the result as PNG.
                    destBitmap.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Clipped image saved to: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Do not swallow – report and re‑throw.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }

    // Helper: creates a simple bitmap with gradient, a rectangle and some text.
    private static void CreateSampleSourceImage(string path, int width, int height)
    {
        using (Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppPArgb))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Background gradient.
                using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    Color.LightBlue,
                    Color.LightGreen,
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillRectangle(bgBrush, 0, 0, width, height);
                }

                // A decorative rectangle.
                using (Pen rectPen = new Pen(Color.DarkBlue, 3))
                {
                    g.DrawRectangle(rectPen, 20, 20, width - 40, height - 40);
                }

                // Centered text.
                using (Font font = new Font("Arial", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (SolidBrush textBrush = new SolidBrush(Color.DarkRed))
                {
                    const string text = "Sample";
                    SizeF textSize = g.MeasureString(text, font);
                    g.DrawString(
                        text,
                        font,
                        textBrush,
                        (width - textSize.Width) / 2,
                        (height - textSize.Height) / 2);
                }
            }

            // Save the generated image as PNG.
            bmp.Save(path, ImageFormat.Png);
        }
    }
}
