using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // All file operations are performed in a safe temporary folder.
        string workFolder = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workFolder);

        string sourcePath = Path.Combine(workFolder, "source.bmp");
        string transformedPath = Path.Combine(workFolder, "transformed.png");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple source image (200x200) with a blue rectangle.
            // ------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.White);
                    using (var brush = new SolidBrush(Color.LightBlue))
                    {
                        g.FillRectangle(brush, 20, 20, 160, 160);
                    }
                }

                // Save the source image – this file will be loaded later.
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
                Console.WriteLine($"Source image saved to: {sourcePath}");
            }

            // ------------------------------------------------------------
            // 2. Load the source image.
            // ------------------------------------------------------------
            using (var original = Image.FromFile(sourcePath))
            {
                // ------------------------------------------------------------
                // 3. Prepare a bitmap that will hold the transformed result.
                // ------------------------------------------------------------
                using (var resultBitmap = new Bitmap(original.Width, original.Height))
                {
                    using (var graphics = Graphics.FromImage(resultBitmap))
                    {
                        graphics.Clear(Color.White);

                        // ------------------------------------------------------------
                        // 4. Apply a shear (skew) transformation.
                        // ------------------------------------------------------------
                        var shearMatrix = new Matrix();
                        // Shear X by 0.5 (45 degrees approx), Y unchanged.
                        shearMatrix.Shear(0.5f, 0f);
                        graphics.Transform = shearMatrix;

                        // ------------------------------------------------------------
                        // 5. Draw the original image onto the transformed graphics surface.
                        // ------------------------------------------------------------
                        graphics.DrawImage(original, new Point(0, 0));

                        // Reset transform so subsequent drawing uses normal coordinates.
                        graphics.ResetTransform();

                        // ------------------------------------------------------------
                        // 6. Draw a red polygon on top of the sheared image.
                        // ------------------------------------------------------------
                        using (var pen = new Pen(Color.Red, 3))
                        {
                            Point[] polygonPoints = new Point[]
                            {
                                new Point(50, 150),
                                new Point(150, 150),
                                new Point(100, 50)
                            };
                            graphics.DrawPolygon(pen, polygonPoints);
                        }
                    }

                    // ------------------------------------------------------------
                    // 7. Save the final image as PNG.
                    // ------------------------------------------------------------
                    resultBitmap.Save(transformedPath, ImageFormat.Png);
                    Console.WriteLine($"Transformed image saved to: {transformedPath}");
                }
            }

            // ------------------------------------------------------------
            // 8. Verify that the output file exists and report its size.
            // ------------------------------------------------------------
            if (File.Exists(transformedPath))
            {
                long fileSize = new FileInfo(transformedPath).Length;
                Console.WriteLine($"Output PNG size: {fileSize} bytes");
            }
            else
            {
                Console.Error.WriteLine("Error: Transformed PNG file was not created.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them clearly.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Optional cleanup: uncomment the following lines if you want to remove temporary files.
            // try { if (File.Exists(sourcePath)) File.Delete(sourcePath); } catch { }
            // try { if (File.Exists(transformedPath)) File.Delete(transformedPath); } catch { }
        }
    }
}
