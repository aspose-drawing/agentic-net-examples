using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // All file operations are performed relative to the current directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        string gifPath = Path.Combine(outputDir, "sample.gif");
        string jpegPath = Path.Combine(outputDir, "result.jpg");

        try
        {
            // Ensure the output directory exists.
            Directory.CreateDirectory(outputDir);

            // -----------------------------------------------------------------
            // 1. Create a simple GIF image programmatically (sample input).
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightBlue);
                    using (var pen = new Pen(Color.DarkBlue, 4))
                    {
                        g.DrawEllipse(pen, 20, 20, 160, 160);
                    }
                    using (var brush = new SolidBrush(Color.FromArgb(128, Color.Yellow)))
                    {
                        g.FillEllipse(brush, 60, 60, 80, 80);
                    }
                }

                // Save as GIF using Aspose.Drawing's ImageFormat.Gif.
                sourceBitmap.Save(gifPath, ImageFormat.Gif);
                Console.WriteLine($"Created sample GIF at: {gifPath}");
            }

            // -----------------------------------------------------------------
            // 2. Load the GIF image.
            // -----------------------------------------------------------------
            using (var loadedImage = Image.FromFile(gifPath))
            {
                // Create a new bitmap that will hold the transformed drawing.
                using (var resultBitmap = new Bitmap(loadedImage.Width, loadedImage.Height))
                {
                    using (var graphics = Graphics.FromImage(resultBitmap))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.Clear(Color.White);

                        // -----------------------------------------------------------------
                        // 3. Apply coordinate system transformations.
                        //    Move origin to center, rotate 45°, then move back.
                        // -----------------------------------------------------------------
                        float cx = loadedImage.Width / 2f;
                        float cy = loadedImage.Height / 2f;

                        graphics.TranslateTransform(cx, cy);
                        graphics.RotateTransform(45f);
                        graphics.TranslateTransform(-cx, -cy);

                        // Draw the original GIF onto the transformed canvas.
                        graphics.DrawImage(loadedImage, 0, 0, loadedImage.Width, loadedImage.Height);

                        // Reset transformation for subsequent drawing (optional).
                        graphics.ResetTransform();

                        // -----------------------------------------------------------------
                        // 4. Draw an arc.
                        // -----------------------------------------------------------------
                        using (var arcPen = new Pen(Color.Red, 3))
                        {
                            // Define the bounding rectangle for the arc.
                            Rectangle arcRect = new Rectangle(30, 30, 140, 140);
                            // Start angle = 0°, sweep angle = 270°.
                            graphics.DrawArc(arcPen, arcRect, 0f, 270f);
                        }

                        // -----------------------------------------------------------------
                        // 5. Fill a custom shape (triangle) using a solid brush.
                        // -----------------------------------------------------------------
                        using (var fillBrush = new SolidBrush(Color.FromArgb(180, Color.Green)))
                        {
                            Point[] triangle = new Point[]
                            {
                                new Point(100, 20),
                                new Point(150, 150),
                                new Point(50, 150)
                            };
                            graphics.FillPolygon(fillBrush, triangle);
                        }
                    }

                    // -----------------------------------------------------------------
                    // 6. Export the result as JPEG.
                    // -----------------------------------------------------------------
                    resultBitmap.Save(jpegPath, ImageFormat.Jpeg);
                    Console.WriteLine($"Transformed image saved as JPEG at: {jpegPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Do not swallow the exception – report it and exit with a non‑zero code.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
