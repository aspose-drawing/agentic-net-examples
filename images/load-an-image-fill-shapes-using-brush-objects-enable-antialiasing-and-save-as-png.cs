using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define file names in the current directory (no absolute paths)
        string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "source.png");
        string resultPath = Path.Combine(Directory.GetCurrentDirectory(), "result.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple source image to work with.
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill background
                    g.Clear(Color.White);

                    // Draw a blue ellipse as a visual reference
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        g.DrawEllipse(pen, 20, 20, 160, 160);
                    }
                }

                // Save the source image as PNG
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
                Console.WriteLine($"Source image created at: {sourcePath}");
            }

            // ------------------------------------------------------------
            // Step 2: Load the image, enable anti‑aliasing, fill shapes,
            //         and save the modified image.
            // ------------------------------------------------------------
            using (var image = new Bitmap(sourcePath))
            {
                using (var graphics = Graphics.FromImage(image))
                {
                    // Enable high‑quality anti‑aliasing
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // ---- Fill a semi‑transparent red rectangle ----
                    using (var solidBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        graphics.FillRectangle(solidBrush, 50, 50, 100, 100);
                    }

                    // ---- Fill an ellipse with a linear gradient ----
                    using (var gradientBrush = new LinearGradientBrush(
                               new Rectangle(0, 0, image.Width, image.Height),
                               Color.Yellow,
                               Color.Green,
                               LinearGradientMode.ForwardDiagonal))
                    {
                        graphics.FillEllipse(gradientBrush, 30, 30, 140, 140);
                    }

                    // ---- Fill a star shape using a PathGradientBrush ----
                    PointF[] starPoints = new PointF[]
                    {
                        new PointF(100, 20), new PointF(120, 80), new PointF(180, 80),
                        new PointF(130, 120), new PointF(150, 180), new PointF(100, 140),
                        new PointF(50, 180), new PointF(70, 120), new PointF(20, 80),
                        new PointF(80, 80)
                    };

                    using (var path = new GraphicsPath())
                    {
                        path.AddPolygon(starPoints);

                        using (var pathBrush = new PathGradientBrush(path))
                        {
                            pathBrush.CenterColor = Color.White;
                            pathBrush.SurroundColors = new Color[] { Color.Purple };
                            graphics.FillPath(pathBrush, path);
                        }
                    }

                    // Save the modified image as PNG
                    image.Save(resultPath, ImageFormat.Png);
                    Console.WriteLine($"Result image saved at: {resultPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors – do not swallow them
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
