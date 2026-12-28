using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AsposeDrawingSample
{
    class Program
    {
        static void Main()
        {
            // Define file names relative to the current working directory.
            string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "source.bmp");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            try
            {
                // ------------------------------------------------------------
                // Step 1: Create a simple source bitmap that we will later load.
                // ------------------------------------------------------------
                using (var sourceBitmap = new Bitmap(200, 200))
                {
                    using (var g = Graphics.FromImage(sourceBitmap))
                    {
                        // Fill background with a light colour.
                        g.Clear(Color.LightGray);

                        // Draw a filled rectangle to have something visible.
                        using (var brush = new SolidBrush(Color.Orange))
                        {
                            g.FillRectangle(brush, new Rectangle(20, 20, 160, 160));
                        }
                    }

                    // Save the source bitmap as BMP (any format works for the load step).
                    sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
                }

                // ------------------------------------------------------------
                // Step 2: Load the bitmap, apply transformations, draw an arc,
                //         and save the result as PNG.
                // ------------------------------------------------------------
                using (var bitmap = new Bitmap(sourcePath))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // Use a high‑quality compositing mode.
                        graphics.CompositingQuality = CompositingQuality.HighQuality;

                        // Translate the drawing origin (e.g., 50 px right, 30 px down).
                        graphics.TranslateTransform(50f, 30f);

                        // Create a pen for the arc.
                        using (var pen = new Pen(Color.Blue, 3))
                        {
                            // Draw a semi‑circle (arc) within a 100×100 rectangle.
                            // The rectangle is defined in the transformed coordinate space.
                            var arcRect = new Rectangle(0, 0, 100, 100);
                            graphics.DrawArc(pen, arcRect, 0f, 180f);
                        }

                        // Save the modified bitmap as PNG.
                        bitmap.Save(outputPath, ImageFormat.Png);
                    }
                }

                Console.WriteLine($"Arc drawn and saved successfully to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Do not swallow exceptions – report them and exit with a non‑zero code.
                Console.Error.WriteLine("An error occurred:");
                Console.Error.WriteLine(ex);
                Environment.Exit(1);
            }
            finally
            {
                // Clean up the temporary source file if desired.
                // Comment out the following line if you want to keep the source BMP.
                try { if (File.Exists(sourcePath)) File.Delete(sourcePath); } catch { /* ignore cleanup errors */ }
            }
        }
    }
}
