using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Create a working folder in the user's temporary directory
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeDrawingDemo");
        Directory.CreateDirectory(workDir);

        // Define file paths (relative to the working folder)
        string bmpPath = Path.Combine(workDir, "input.bmp");
        string tiffPath = Path.Combine(workDir, "output.tiff");

        try
        {
            // ------------------------------------------------------------
            // 1. Create a simple BMP image that will be used as input.
            // ------------------------------------------------------------
            using (Bitmap bmp = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    // Fill background with white
                    g.Clear(Color.White);

                    // Draw a small blue rectangle for visual reference
                    using (Brush brush = new SolidBrush(Color.LightBlue))
                    {
                        g.FillRectangle(brush, 20, 20, 60, 40);
                    }
                }

                // Save the bitmap as BMP
                bmp.Save(bmpPath, ImageFormat.Bmp);
                Console.WriteLine($"Created BMP input file at: {bmpPath}");
            }

            // ------------------------------------------------------------
            // 2. Load the BMP, apply coordinate transformations, draw an arc,
            //    and export the result as a TIFF.
            // ------------------------------------------------------------
            using (Image image = Image.FromFile(bmpPath))
            {
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    // Set high-quality rendering options (optional but nice)
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Move the origin to the centre of the image
                    graphics.TranslateTransform(image.Width / 2f, image.Height / 2f);

                    // Rotate the coordinate system 45 degrees clockwise
                    graphics.RotateTransform(45f);

                    // Scale down to 50% in both directions
                    graphics.ScaleTransform(0.5f, 0.5f);

                    // Draw an arc centred at the new origin.
                    // The rectangle is defined relative to the transformed origin.
                    using (Pen pen = new Pen(Color.Red, 3))
                    {
                        RectangleF arcRect = new RectangleF(-50, -50, 100, 100);
                        float startAngle = 0f;   // degrees
                        float sweepAngle = 270f; // degrees
                        graphics.DrawArc(pen, arcRect, startAngle, sweepAngle);
                    }
                }

                // Save the modified image as TIFF
                image.Save(tiffPath, ImageFormat.Tiff);
                Console.WriteLine($"Saved TIFF output file at: {tiffPath}");
            }

            // ------------------------------------------------------------
            // 3. Verify that the TIFF file was created successfully.
            // ------------------------------------------------------------
            if (File.Exists(tiffPath))
            {
                FileInfo info = new FileInfo(tiffPath);
                if (info.Length > 0)
                {
                    Console.WriteLine($"TIFF file verification succeeded (size: {info.Length} bytes).");
                }
                else
                {
                    Console.Error.WriteLine("TIFF file was created but appears to be empty.");
                }
            }
            else
            {
                Console.Error.WriteLine("Failed to create the TIFF output file.");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors; do not swallow them.
            Console.Error.WriteLine($"An error occurred: {ex.GetType().Name} - {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
        finally
        {
            // Optional cleanup: uncomment the following lines if you want to delete the temporary files.
            // try { if (File.Exists(bmpPath)) File.Delete(bmpPath); } catch { }
            // try { if (File.Exists(tiffPath)) File.Delete(tiffPath); } catch { }
        }
    }
}
