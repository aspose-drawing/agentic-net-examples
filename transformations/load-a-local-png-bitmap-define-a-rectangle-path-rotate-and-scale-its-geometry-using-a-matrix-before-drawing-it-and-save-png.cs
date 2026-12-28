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
            // Working directory – all files are created here so no absolute paths are used.
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string sourcePath = Path.Combine(baseDir, "source.png");
            string outputPath = Path.Combine(baseDir, "output.png");

            // -----------------------------------------------------------------
            // 1. Create a sample PNG bitmap if it does not already exist.
            // -----------------------------------------------------------------
            if (!File.Exists(sourcePath))
            {
                using (var bmp = new Bitmap(200, 200))
                {
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.LightGray);

                        // Draw a blue ellipse.
                        using (var pen = new Pen(Color.Blue, 5))
                        {
                            g.DrawEllipse(pen, 20, 20, 160, 160);
                        }

                        // Draw a semi‑transparent red square.
                        using (var brush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                        {
                            g.FillRectangle(brush, 50, 50, 100, 100);
                        }
                    }

                    bmp.Save(sourcePath, ImageFormat.Png);
                }

                Console.WriteLine($"Sample source image created at: {sourcePath}");
            }

            // -----------------------------------------------------------------
            // 2. Load the local PNG bitmap.
            // -----------------------------------------------------------------
            using (var sourceImage = new Bitmap(sourcePath))
            {
                // -----------------------------------------------------------------
                // 3. Prepare an output bitmap (same dimensions for simplicity).
                // -----------------------------------------------------------------
                using (var outputBmp = new Bitmap(sourceImage.Width, sourceImage.Height))
                {
                    using (var graphics = Graphics.FromImage(outputBmp))
                    {
                        graphics.Clear(Color.White);

                        // -----------------------------------------------------------------
                        // 4. Define a rectangle path that matches the source image bounds.
                        // -----------------------------------------------------------------
                        using (var rectPath = new GraphicsPath())
                        {
                            rectPath.AddRectangle(new Rectangle(0, 0, sourceImage.Width, sourceImage.Height));

                            // Clip to the rectangle path (demonstrates path usage).
                            using (var clipRegion = new Region(rectPath))
                            {
                                graphics.SetClip(clipRegion, CombineMode.Replace);
                            }

                            // -----------------------------------------------------------------
                            // 5. Build a transformation matrix: rotate 45° and scale to 50%.
                            // -----------------------------------------------------------------
                            using (var transform = new Matrix())
                            {
                                // Rotate around the centre of the image.
                                float cx = sourceImage.Width / 2f;
                                float cy = sourceImage.Height / 2f;

                                transform.Translate(-cx, -cy);   // Move centre to origin.
                                transform.Rotate(45);            // Rotate.
                                transform.Scale(0.5f, 0.5f);      // Scale.
                                transform.Translate(cx, cy);     // Move back.

                                graphics.Transform = transform;

                                // -----------------------------------------------------------------
                                // 6. Draw the source image using the transformed graphics context.
                                // -----------------------------------------------------------------
                                graphics.DrawImage(sourceImage, new Point(0, 0));
                            }
                        }
                    }

                    // -----------------------------------------------------------------
                    // 7. Save the transformed image as PNG.
                    // -----------------------------------------------------------------
                    outputBmp.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Transformed image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine($"Error: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
