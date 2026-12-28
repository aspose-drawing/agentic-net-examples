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
        // Define relative paths for the temporary files
        string workDir = Path.Combine(Environment.CurrentDirectory, "AsposeDrawingDemo");
        string baseImagePath = Path.Combine(workDir, "base.bmp");
        string outputImagePath = Path.Combine(workDir, "result.png");

        try
        {
            // Ensure the working directory exists
            Directory.CreateDirectory(workDir);

            // ------------------------------------------------------------
            // Step 1: Create a simple base image (light gray background with text)
            // ------------------------------------------------------------
            using (var baseBitmap = new Bitmap(400, 300))
            {
                using (var g = Graphics.FromImage(baseBitmap))
                {
                    // Fill background
                    using (var backBrush = new SolidBrush(Color.LightGray))
                    {
                        g.FillRectangle(backBrush, 0, 0, baseBitmap.Width, baseBitmap.Height);
                    }

                    // Draw some sample text
                    using (var textFont = new Font("Arial", 24, FontStyle.Bold))
                    using (var textBrush = new SolidBrush(Color.DarkSlateGray))
                    {
                        var text = "Base Image";
                        var textSize = g.MeasureString(text, textFont);
                        var textPos = new PointF(
                            (baseBitmap.Width - textSize.Width) / 2,
                            (baseBitmap.Height - textSize.Height) / 2);
                        g.DrawString(text, textFont, textBrush, textPos);
                    }
                }

                // Save the base bitmap in BMP format (any format works for the demo)
                baseBitmap.Save(baseImagePath, ImageFormat.Bmp);
            }

            // ------------------------------------------------------------
            // Step 2: Load the image we just created
            // ------------------------------------------------------------
            using (var loadedBitmap = new Bitmap(baseImagePath))
            {
                // ------------------------------------------------------------
                // Step 3: Overlay vector graphics onto the loaded image
                // ------------------------------------------------------------
                using (var graphics = Graphics.FromImage(loadedBitmap))
                {
                    // Enable high-quality rendering
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // 3a) Draw a semi‑transparent red ellipse
                    using (var ellipsePen = new Pen(Color.FromArgb(180, 255, 0, 0), 5))
                    {
                        var ellipseRect = new Rectangle(50, 50, 300, 200);
                        graphics.DrawEllipse(ellipsePen, ellipseRect);
                    }

                    // 3b) Draw a blue diagonal line
                    using (var linePen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawLine(linePen, 0, 0, loadedBitmap.Width, loadedBitmap.Height);
                    }

                    // 3c) Draw a custom triangle using GraphicsPath
                    using (var path = new GraphicsPath())
                    {
                        Point[] trianglePoints = {
                            new Point(200, 30),
                            new Point(350, 250),
                            new Point(50, 250)
                        };
                        path.AddPolygon(trianglePoints);

                        using (var fillBrush = new SolidBrush(Color.FromArgb(120, 0, 255, 0)))
                        using (var outlinePen = new Pen(Color.Green, 2))
                        {
                            graphics.FillPath(fillBrush, path);
                            graphics.DrawPath(outlinePen, path);
                        }
                    }

                    // 3d) Add a caption at the bottom
                    using (var captionFont = new Font("Arial", 16, FontStyle.Italic))
                    using (var captionBrush = new SolidBrush(Color.Black))
                    {
                        string caption = "Overlay Example";
                        var captionSize = graphics.MeasureString(caption, captionFont);
                        var captionPos = new PointF(
                            (loadedBitmap.Width - captionSize.Width) / 2,
                            loadedBitmap.Height - captionSize.Height - 10);
                        graphics.DrawString(caption, captionFont, captionBrush, captionPos);
                    }
                }

                // ------------------------------------------------------------
                // Step 4: Save the resulting image as PNG
                // ------------------------------------------------------------
                loadedBitmap.Save(outputImagePath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 5: Verify that the PNG file was created
            // ------------------------------------------------------------
            if (File.Exists(outputImagePath))
            {
                Console.WriteLine($"Success! PNG image saved to: {outputImagePath}");
            }
            else
            {
                Console.Error.WriteLine("Error: PNG file was not created.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors without swallowing them
            Console.Error.WriteLine($"An exception occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
