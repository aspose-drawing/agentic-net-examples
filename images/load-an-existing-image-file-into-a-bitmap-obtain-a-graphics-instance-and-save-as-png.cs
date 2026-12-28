using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Prepare directories
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(dataDir);
        Directory.CreateDirectory(outputDir);

        // Paths for the temporary source image and the final PNG
        string sourcePath = Path.Combine(dataDir, "sample.bmp");
        string pngPath = Path.Combine(outputDir, "result.png");

        try
        {
            // -----------------------------------------------------------------
            // Step 1: Create a simple source bitmap and save it to disk.
            // -----------------------------------------------------------------
            using (var sourceBitmap = new Bitmap(200, 200))
            {
                // Fill background and draw a red ellipse
                using (var g = Graphics.FromImage(sourceBitmap))
                {
                    g.Clear(Color.LightGray);
                    using (var brush = new SolidBrush(Color.Red))
                    {
                        g.FillEllipse(brush, new Rectangle(20, 20, 160, 160));
                    }
                }

                // Save as BMP (any format works as source)
                sourceBitmap.Save(sourcePath, ImageFormat.Bmp);
            }

            // -----------------------------------------------------------------
            // Step 2: Load the existing image file into a Bitmap.
            // -----------------------------------------------------------------
            using (var loadedBitmap = new Bitmap(sourcePath))
            {
                // Obtain a Graphics instance for the loaded bitmap.
                using (var graphics = Graphics.FromImage(loadedBitmap))
                {
                    // Optional: draw a blue diagonal line to prove we have a graphics context.
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        graphics.DrawLine(pen, 0, 0, loadedBitmap.Width, loadedBitmap.Height);
                    }
                }

                // -----------------------------------------------------------------
                // Step 3: Save the bitmap as PNG.
                // -----------------------------------------------------------------
                loadedBitmap.Save(pngPath, ImageFormat.Png);
            }

            // Verify the output file exists and report its size.
            if (File.Exists(pngPath))
            {
                long fileSize = new FileInfo(pngPath).Length;
                Console.WriteLine($"PNG image successfully saved to '{pngPath}'. Size: {fileSize} bytes.");
            }
            else
            {
                Console.Error.WriteLine("Failed to create the PNG file.");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            // Report the error and exit with a non‑zero code.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
            Environment.Exit(1);
        }
    }
}
