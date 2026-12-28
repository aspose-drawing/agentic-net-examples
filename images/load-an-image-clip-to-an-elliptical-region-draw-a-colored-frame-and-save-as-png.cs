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
        string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "source.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "clipped.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a sample source image and save it to disk.
            // ------------------------------------------------------------
            const int width = 400;
            const int height = 300;

            using (var sourceBitmap = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background with a vertical gradient
                    using (var brush = new LinearGradientBrush(
                        new Point(0, 0),
                        new Point(0, height),
                        Color.LightSkyBlue,
                        Color.SteelBlue))
                    {
                        g.FillRectangle(brush, 0, 0, width, height);
                    }

                    // Draw some sample shapes to make the image interesting
                    using (var pen = new Pen(Color.Yellow, 3))
                    {
                        g.DrawRectangle(pen, 50, 50, width - 100, height - 100);
                        g.DrawLine(pen, 0, 0, width, height);
                        g.DrawLine(pen, width, 0, 0, height);
                    }
                }

                // Save the source image as PNG
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
                Console.WriteLine($"Sample source image created at: {sourcePath}");
            }

            // ------------------------------------------------------------
            // 2. Load the image, clip it to an ellipse, draw a colored frame,
            //    and save the result as PNG.
            // ------------------------------------------------------------
            using (var source = new Bitmap(sourcePath))
            {
                using (var result = new Bitmap(source.Width, source.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(result))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;

                        // Create an elliptical clipping path that matches the image bounds
                        using (GraphicsPath ellipsePath = new GraphicsPath())
                        {
                            ellipsePath.AddEllipse(0, 0, source.Width, source.Height);
                            graphics.SetClip(ellipsePath, CombineMode.Replace);

                            // Draw the source image within the clipped region
                            graphics.DrawImage(source, 0, 0, source.Width, source.Height);
                        }

                        // Draw a colored frame (red, 5 px thick) around the ellipse
                        using (Pen framePen = new Pen(Color.Red, 5))
                        {
                            // Adjust rectangle so the full pen width stays inside the image
                            float inset = framePen.Width / 2;
                            graphics.DrawEllipse(
                                framePen,
                                inset,
                                inset,
                                source.Width - framePen.Width,
                                source.Height - framePen.Width);
                        }
                    }

                    // Save the final image as PNG
                    result.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Clipped image with frame saved at: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report and rethrow
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            throw;
        }
    }
}
