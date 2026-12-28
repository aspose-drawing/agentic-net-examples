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
            // Prepare folders and file names (relative to the current directory)
            string outputDir = Path.Combine(Environment.CurrentDirectory, "output");
            Directory.CreateDirectory(outputDir);

            string inputPath = Path.Combine(outputDir, "original.png");
            string outputPath = Path.Combine(outputDir, "clipped.png");

            // -----------------------------------------------------------------
            // 1. Create a sample source image (200x200) with some graphics.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    g.Clear(Color.LightBlue);

                    // Draw a red rectangle
                    using (var rectPen = new Pen(Color.Red, 5))
                    {
                        g.DrawRectangle(rectPen, 20, 20, 160, 160);
                    }

                    // Draw some text
                    using (var font = new Font("Arial", 20))
                    using (var textBrush = new SolidBrush(Color.DarkGreen))
                    {
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        g.DrawString("Sample", font, textBrush, new PointF(30, 80));
                    }
                }

                // Save the source image as PNG
                sourceBitmap.Save(inputPath, ImageFormat.Png);
                Console.WriteLine($"Sample source image saved to: {inputPath}");
            }

            // -----------------------------------------------------------------
            // 2. Load the image, clip to an ellipse, draw a border, and save.
            // -----------------------------------------------------------------
            using (var original = (Bitmap)Image.FromFile(inputPath))
            {
                // Destination bitmap with alpha channel (transparent background)
                using (var clipped = new Bitmap(original.Width, original.Height, PixelFormat.Format32bppArgb))
                {
                    using (var g = Graphics.FromImage(clipped))
                    {
                        // Optional: improve quality
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                        // Create an elliptical clipping region covering the whole image
                        using (var clipPath = new GraphicsPath())
                        {
                            clipPath.AddEllipse(new Rectangle(0, 0, original.Width, original.Height));
                            g.SetClip(clipPath);

                            // Draw the original image inside the clipping region
                            g.DrawImage(original, 0, 0);
                        }

                        // Draw an elliptical border (outside the clipping region)
                        using (var borderPen = new Pen(Color.Black, 3))
                        {
                            // Inset ensures the border is drawn inside the image bounds
                            borderPen.Alignment = PenAlignment.Inset;
                            g.DrawEllipse(borderPen, 0, 0, original.Width - 1, original.Height - 1);
                        }
                    }

                    // Save the result as PNG
                    clipped.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Clipped image with border saved to: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors clearly.
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex);
        }
    }
}
