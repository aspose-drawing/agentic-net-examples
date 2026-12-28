using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static int Main()
    {
        // Define a working folder inside the user's temporary directory.
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        try
        {
            Directory.CreateDirectory(workFolder);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create working directory '{workFolder}': {ex.Message}");
            return 1;
        }

        // File names (relative to the working folder, no absolute paths are hard‑coded).
        string sourcePath = Path.Combine(workFolder, "source.png");
        string resultPath = Path.Combine(workFolder, "clipped.png");

        try
        {
            // -----------------------------------------------------------------
            // 1. Create a sample source image (200x200) with some graphics.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightGray);
                    using (var brush = new SolidBrush(Color.CornflowerBlue))
                    {
                        // Draw a filled rectangle in the centre.
                        g.FillRectangle(brush, 50, 50, 100, 100);
                    }
                }

                // Save the source image as PNG.
                sourceBitmap.Save(sourcePath, ImageFormat.Png);
            }

            // -----------------------------------------------------------------
            // 2. Load the source image.
            // -----------------------------------------------------------------
            using (var original = new Bitmap(sourcePath))
            {
                // Create a new bitmap that will hold the clipped result.
                using (var resultBitmap = new Bitmap(original.Width, original.Height, PixelFormat.Format32bppPArgb))
                {
                    using (var g = Graphics.FromImage(resultBitmap))
                    {
                        // Ensure high‑quality rendering.
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.Clear(Color.Transparent);

                        // -----------------------------------------------------------------
                        // 3. Define an elliptical clipping region that fits the whole image.
                        // -----------------------------------------------------------------
                        using (var ellipsePath = new GraphicsPath())
                        {
                            ellipsePath.AddEllipse(0, 0, original.Width, original.Height);
                            g.SetClip(ellipsePath, CombineMode.Replace);

                            // Draw the original image inside the clipped region.
                            g.DrawImage(original, 0, 0, original.Width, original.Height);

                            // -----------------------------------------------------------------
                            // 4. Draw a colored outline around the ellipse.
                            // -----------------------------------------------------------------
                            using (var pen = new Pen(Color.Red, 5))
                            {
                                // The pen draws on the edge of the ellipse; offset by half the width
                                // to keep the whole stroke visible inside the bitmap.
                                g.DrawPath(pen, ellipsePath);
                            }
                        }
                    }

                    // Save the final image as PNG.
                    resultBitmap.Save(resultPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Clipped image saved to: {resultPath}");
            return 0;
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
        finally
        {
            // Optional cleanup: keep the files for inspection, or uncomment to delete.
            // try { if (File.Exists(sourcePath)) File.Delete(sourcePath); } catch { }
            // try { if (File.Exists(resultPath)) File.Delete(resultPath); } catch { }
        }
    }
}
